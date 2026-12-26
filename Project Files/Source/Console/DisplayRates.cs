/*  DisplayRates.cs

This file is part of a program that implements a Software-Defined Radio.

This code/file can be found on GitHub : https://github.com/ramdor/Thetis

Copyright (C) 2026 Richard Samphire MW0LGE

This program is free software; you can redistribute it and/or
modify it under the terms of the GNU General Public License
as published by the Free Software Foundation; either version 2
of the License, or (at your option) any later version.

This program is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU General Public License for more details.

You should have received a copy of the GNU General Public License
along with this program; if not, write to the Free Software
Foundation, Inc., 51 Franklin Street, Fifth Floor, Boston, MA  02110-1301, USA.

The author can be reached by email at

mw0lge@grange-lane.co.uk
*/
//
//============================================================================================//
// Dual-Licensing Statement (Applies Only to Author's Contributions, Richard Samphire MW0LGE) //
// ------------------------------------------------------------------------------------------ //
// For any code originally written by Richard Samphire MW0LGE, or for any modifications       //
// made by him, the copyright holder for those portions (Richard Samphire) reserves the       //
// right to use, license, and distribute such code under different terms, including           //
// closed-source and proprietary licences, in addition to the GNU General Public License      //
// granted above. Nothing in this statement restricts any rights granted to recipients under  //
// the GNU GPL. Code contributed by others (not Richard Samphire) remains licensed under      //
// its original terms and is not affected by this dual-licensing statement in any way.        //
// Richard Samphire can be reached by email at :  mw0lge@grange-lane.co.uk                    //
//============================================================================================//

// MW0LGE(ai) Fractional display rates. All monitor discovery runs on the UI thread.
namespace Thetis
{
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Globalization;
    using System.Linq;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;
    using SharpDX.DXGI;

    internal sealed class MonitorRates
    {
        internal readonly string Device;
        internal readonly int Width, Height;
        internal readonly double Hz;
        internal readonly double[] Supported;
        internal readonly string Details;
        internal readonly int Lines;

        internal MonitorRates(string device, int width, int height, double hz, IEnumerable<double> rates)
        {
            Device = device;
            Width = width;
            Height = height;
            Hz = hz;
            Supported = rates.Concat(new[] { hz }).Where(x => x > 1).Distinct().OrderBy(x => x).ToArray();
            string name = device.Replace(@"\\.\", "");
            List<string> lines = new List<string> { hz > 1 ? $"{name}    {width} x {height}    {Format(hz)} Hz" : "Monitor refresh unavailable" };
            string line = "Supported Hz";
            foreach (string value in Supported.Select(Format).Distinct())
            {
                if (line.Length + value.Length > 46)
                {
                    lines.Add(line);
                    line = "";
                }
                line += "  " + value;
            }
            if (Supported.Length > 0) lines.Add(line);
            Details = string.Join("\n", lines);
            Lines = lines.Count;
        }

        internal static string Format(double rate) => rate.ToString("0.###", CultureInfo.InvariantCulture);

        // Windowed DXGI still takes a rational. The frame pacer uses the original double.
        internal static Rational Ratio(double rate)
        {
            if (rate == Math.Truncate(rate)) return new Rational((int)rate, 1);
            if (Math.Abs(rate * 1001 - Math.Round(rate * 1001)) < 0.000001)
                return new Rational((int)Math.Round(rate * 1001), 1001);
            const int scale = 1000000;
            return new Rational((int)Math.Round(rate * scale), scale);
        }

        // The paths use DISPLAYCONFIG_SOURCE_DEVICE_NAME to match a WinForms screen.
        // The mode union is 48 bytes on both platforms. Only the active signal fields are needed.
        [StructLayout(LayoutKind.Sequential)]
        private struct AdapterId { internal uint Low, High; }

        [StructLayout(LayoutKind.Sequential)]
        private struct Frequency
        {
            internal uint Numerator, Denominator;
            internal double Hz => Denominator == 0 ? 0 : (double)Numerator / Denominator;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct Path
        {
            internal AdapterId SourceAdapter;
            internal uint SourceId, SourceMode, SourceFlags;
            internal AdapterId TargetAdapter;
            internal uint TargetId, TargetMode, Technology, Rotation, Scaling;
            internal Frequency Refresh;
            internal uint Scan, Available, TargetFlags, Flags;
        }

        [StructLayout(LayoutKind.Explicit, Size = 64)]
        private struct Mode
        {
            [FieldOffset(0)] internal uint Type;
            [FieldOffset(16)] internal int Width;
            [FieldOffset(20)] internal int Height;
            [FieldOffset(32)] internal Frequency VSync;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct SourceName
        {
            internal uint Type, Size;
            internal AdapterId Adapter;
            internal uint Id;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] internal string Device;
        }

        [DllImport("user32.dll")]
        private static extern int GetDisplayConfigBufferSizes(uint flags, out uint paths, out uint modes);
        [DllImport("user32.dll")]
        private static extern int QueryDisplayConfig(uint flags, ref uint count, [Out] Path[] paths,
            ref uint mode_count, [Out] Mode[] modes, IntPtr topology);
        [DllImport("user32.dll")]
        private static extern int DisplayConfigGetDeviceInfo(ref SourceName name);

        private static double activeRate(string device, ref int width, ref int height)
        {
            const uint active_paths = 2;
            for (int attempt = 0; attempt < 2; attempt++)
            {
                if (GetDisplayConfigBufferSizes(active_paths, out uint count, out uint mode_count) != 0) break;
                Path[] paths = new Path[count];
                Mode[] modes = new Mode[mode_count];
                int result = QueryDisplayConfig(active_paths, ref count, paths, ref mode_count, modes, IntPtr.Zero);
                if (result == 122) continue; // Topology changed between calls.
                if (result != 0) break;

                for (int i = 0; i < count; i++)
                {
                    Path path = paths[i];
                    SourceName name = new SourceName { Type = 1, Size = (uint)Marshal.SizeOf(typeof(SourceName)),
                        Adapter = path.SourceAdapter, Id = path.SourceId };
                    if (DisplayConfigGetDeviceInfo(ref name) != 0 || name.Device != device) continue;
                    if (path.SourceMode < mode_count && modes[path.SourceMode].Type == 1)
                    {
                        width = modes[path.SourceMode].Width;
                        height = modes[path.SourceMode].Height;
                    }
                    if (path.Refresh.Hz > 1) return path.Refresh.Hz;
                    if (path.TargetMode < mode_count && modes[path.TargetMode].Type == 2)
                        return modes[path.TargetMode].VSync.Hz;
                }
            }
            return 0;
        }

        private static void addModes(string device, int width, int height, List<double> rates)
        {
            using (Factory1 factory = new Factory1())
            for (int i = 0; i < factory.GetAdapterCount1(); i++)
            using (Adapter1 adapter = factory.GetAdapter1(i))
            for (int j = 0; j < adapter.GetOutputCount(); j++)
            using (Output output = adapter.GetOutput(j))
            {
                if (output.Description.DeviceName != device) continue;
                foreach (ModeDescription mode in output.GetDisplayModeList(SharpDX.DXGI.Format.B8G8R8A8_UNorm, DisplayModeEnumerationFlags.Scaling))
                {
                    if (mode.Width == width && mode.Height == height && mode.RefreshRate.Denominator > 0)
                        rates.Add((double)mode.RefreshRate.Numerator / mode.RefreshRate.Denominator);
                }
                return;
            }
        }

        internal static MonitorRates Read(Screen screen)
        {
            int width = screen.Bounds.Width, height = screen.Bounds.Height;
            string device = screen.DeviceName;
            double hz = 0;
            try { hz = activeRate(device, ref width, ref height); }
            catch (EntryPointNotFoundException) { }
            if (hz <= 1) hz = Display.GetLegacyMonitorHz(device);

            List<double> rates = new List<double>();
            try { addModes(device, width, height, rates); }
            catch (SharpDX.SharpDXException) { } // Remote sessions may have no DXGI mode list.
            return new MonitorRates(device, width, height, hz > 1 ? hz : 0, rates);
        }
    }

    // MW0LGE(ai) Only commit an explicit choice or a completed edit. Never save the rounded caption.
    public sealed class DisplayRateBox : ComboBox
    {
        private static readonly int[] _presets = { 10, 15, 20, 24, 25, 30, 50, 60, 75, 90, 100, 120, 144, 165, 180, 200, 240, 360, 480, 640 };

        private sealed class Choice
        {
            internal double Rate;
            internal string Note;
            public override string ToString() => MonitorRates.Format(Rate);
        }

        private double _shown = 60;
        internal double Manual { get; private set; } = 60;
        internal event EventHandler RateChanged;

        public DisplayRateBox()
        {
            DrawMode = DrawMode.OwnerDrawFixed;
            DropDownWidth = 211;
            MaxDropDownItems = 15;
            IntegralHeight = true;
            Text = "60";
        }

        internal void Populate(MonitorRates monitor)
        {
            Dictionary<string, Choice> options = new Dictionary<string, Choice>();
            void add(double rate, string note)
            {
                if (rate >= 1 && rate <= Console.MAX_FPS)
                    options[MonitorRates.Format(rate)] = new Choice { Rate = rate, Note = note };
            }

            foreach (int rate in _presets) add(rate, "");
            foreach (double rate in monitor.Supported) add(rate, "Monitor");
            // MW0LGE(ai) Offer refresh fractions with or without VSync.
            for (int divisor = 2; divisor <= 4; divisor++)
                add(monitor.Hz / divisor, "1/" + divisor + " refresh");
            add(monitor.Hz, "Current monitor");

            BeginUpdate();
            try
            {
                Items.Clear();
                Items.AddRange(options.Values.OrderBy(x => x.Rate).ToArray());
                ShowRate(_shown);
            }
            finally { EndUpdate(); }
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= Items.Count) return;
            Choice item = (Choice)Items[e.Index];
            e.DrawBackground();
            TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine;
            TextRenderer.DrawText(e.Graphics, item.ToString(), e.Font, e.Bounds, e.ForeColor, flags);
            TextRenderer.DrawText(e.Graphics, item.Note, e.Font, e.Bounds, e.ForeColor, flags | TextFormatFlags.Right);
            e.DrawFocusRectangle();
        }

        internal void ShowRate(double rate)
        {
            _shown = rate;
            string text = MonitorRates.Format(rate);
            SelectedIndex = FindStringExact(text);
            Text = text;
        }

        internal void SetManual(double rate)
        {
            if (!(rate >= 1 && rate <= Console.MAX_FPS)) return;
            ShowRate(rate);
            if (rate == Manual) return;
            Manual = rate;
            RateChanged?.Invoke(this, EventArgs.Empty);
        }

        protected override void OnSelectionChangeCommitted(EventArgs e)
        {
            if (SelectedItem is Choice item) SetManual(item.Rate);
            base.OnSelectionChangeCommitted(e);
        }

        private void commitEdit()
        {
            if (!Enabled || Text == MonitorRates.Format(_shown)) return;
            if (double.TryParse(Text.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out double rate) && rate >= 1 && rate <= Console.MAX_FPS)
                SetManual(rate);
            else ShowRate(_shown);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (!DroppedDown && (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Escape))
            {
                if (e.KeyCode == Keys.Enter) commitEdit();
                else ShowRate(_shown);
                e.SuppressKeyPress = true;
            }
            else base.OnKeyDown(e);
        }

        protected override void OnLeave(EventArgs e)
        {
            commitEdit();
            base.OnLeave(e);
        }
    }

    public partial class Setup
    {
        private bool _refresh_modes, _rate_applied;

        private void initDisplayRates()
        {
            toolTip1.SetToolTip(chkFollowMonitor, "Match the monitor under the spectrum, even when moving Thetis. Untick to restore your manual FPS.");
            toolTip1.SetToolTip(udDisplayFPS, "Type an FPS limit or pick one. Monitor rates are for the current resolution. This does not change Windows settings.");
            toolTip1.SetToolTip(btnGetMonitorHz, "Copy the current monitor refresh rate to the FPS limit once.");
            udDisplayFPS.RateChanged += (s, e) =>
            {
                if (initializing || _gettingOptions) return;
                if (!m_lstUpdatedControls.Contains("udDisplayFPS")) m_lstUpdatedControls.Add("udDisplayFPS");
                applyDisplayRate();
            };
            chkFollowMonitor.CheckedChanged += (s, e) => { if (!initializing && !_gettingOptions) applyDisplayRate(); };
            grpDisplayRefreshRates.VisibleChanged += (s, e) =>
            {
                if (grpDisplayRefreshRates.Visible && !initializing) DisplaySettingsChanged();
            };
            _monitor_timer.Tick += (s, e) =>
            {
                _monitor_timer.Stop();
                if (console.WindowState == FormWindowState.Minimized || initializing) return;
                refreshMonitor(_refresh_modes);
            };
            console.LocationChanged += monitorMoved;
            console.SizeChanged += monitorMoved;
            console.SpectrumPanel.HandleCreated += monitorMoved;
            console.SpectrumPanel.Resize += monitorMoved;
            console.SpectrumPanel.LocationChanged += monitorMoved;
            Disposed += (s, e) =>
            {
                console.LocationChanged -= monitorMoved;
                console.SizeChanged -= monitorMoved;
                console.SpectrumPanel.HandleCreated -= monitorMoved;
                console.SpectrumPanel.Resize -= monitorMoved;
                console.SpectrumPanel.LocationChanged -= monitorMoved;
            };
        }

        private void monitorMoved(object sender, EventArgs e)
        {
            if (IsDisposed || Disposing) return;
            _monitor_timer.Stop();
            _monitor_timer.Start();
        }

        internal void DisplaySettingsChanged()
        {
            _refresh_modes = true;
            monitorMoved(this, EventArgs.Empty);
        }

        private void refreshMonitor(bool force)
        {
            Control panel = console.SpectrumPanel;
            Screen screen = Screen.FromControl(panel.IsHandleCreated ? panel : (Control)console);
            if (!force && Display.Monitor.Device == screen.DeviceName) return;
            _refresh_modes = false;
            Display.Monitor = MonitorRates.Read(screen);
            udDisplayFPS.Populate(Display.Monitor);
            applyDisplayRate();
        }

        private void restoreDisplayRate(Dictionary<string, string> options)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<Dictionary<string, string>>(restoreDisplayRate), options);
                return;
            }
            if (!options.TryGetValue("udDisplayFPS", out string text) ||
                !double.TryParse(text?.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double rate) ||
                double.IsNaN(rate) || double.IsInfinity(rate)) rate = 60;
            udDisplayFPS.SetManual(Math.Max(1, Math.Min(Console.MAX_FPS, rate)));
            if (!initializing) applyDisplayRate();
        }

        private void applyDisplayRate()
        {
            MonitorRates monitor = Display.Monitor;
            bool available = monitor.Hz >= 1 && monitor.Hz <= Console.MAX_FPS;
            bool profiling = _fps_profile_settings != null;
            double rate = profiling ? Console.MAX_FPS : chkFollowMonitor.Checked && available ? monitor.Hz : udDisplayFPS.Manual;
            chkFollowMonitor.Enabled = !profiling;
            udDisplayFPS.Enabled = !profiling && !chkFollowMonitor.Checked;
            btnGetMonitorHz.Enabled = available && udDisplayFPS.Enabled;
            udDisplayFPS.ShowRate(rate);
            double multiple = Math.Max(1, Math.Round(monitor.Hz / rate));
            bool mismatch = chkVSyncDX.Checked && available && Math.Abs(monitor.Hz - rate * multiple) > monitor.Hz * 0.001;
            lblMonitorRate.Text = monitor.Hz > 0 ? MonitorRates.Format(monitor.Hz) + " Hz" + (mismatch ? "\r\nVSync offset" : "") : "Hz unknown";
            lblMonitorRate.ForeColor = mismatch ? Color.DarkOrange : SystemColors.ControlText;
            toolTip1.SetToolTip(lblMonitorRate, mismatch ?
                "The FPS limit does not divide evenly into the active refresh rate. Try Follow Hz or a fraction of the refresh rate." :
                "Current Windows refresh rate for the monitor containing most of the spectrum.");
            if (_rate_applied && console.DisplayFPS == rate) return;
            _rate_applied = true;
            console.DisplayFPS = rate;
            Display.ResetDX2DModeDescription();
            udDisplayAVGTime_ValueChanged(this, EventArgs.Empty);
            udRX2DisplayAVGTime_ValueChanged(this, EventArgs.Empty);
            setWaterFallCalculatedDelayText();
        }
    }
}
