/*  VacRouter.cs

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

// MW0LGE(ai) VAC numbers are persistent. Only the first two own legacy Setup controls.
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using Newtonsoft.Json;

namespace Thetis
{
    internal enum VacDirection { Output, Input, Duplex }
    internal enum VacFormat { Audio, RX1_IQ, RX2_IQ }
    internal enum VacGate { Off, RX, TX, Both }
    internal enum VacChannels { Stereo, Mono, Left, Right, Swap }
    // MW0LGE(ai) Legacy minima are sample counts. Only the maxima must be powers of two.
    internal enum VacWindow { N1 = 1, N2 = 2, N4 = 4, N8 = 8, N16 = 16, N32 = 32, N64 = 64, N128 = 128,
        N256 = 256, N512 = 512, N1024 = 1024, N2048 = 2048, N4096 = 4096,
        N8192 = 8192, N16384 = 16384, N32768 = 32768, N65536 = 65536, N131072 = 131072, N262144 = 262144,
        N524288 = 524288, N1048576 = 1048576, N2097152 = 2097152, N4194304 = 4194304,
        N8388608 = 8388608, N16777216 = 16777216 }

    [JsonObject, TypeConverter(typeof(ExpandableObjectConverter))]
    internal sealed class VacClock
    {
        // MW0LGE(ai) Share the setting descriptions with the optimiser.
        internal const string GainHelp = "How strongly Thetis corrects the buffer level. Too much correction can make it swing back and forth.";
        internal const string SlewHelp = "How long audio fades in or out to soften a buffer glitch. Clock presets keep your current value.";
        internal const string PropMinHelp = "How many readings to collect before correcting the average buffer level. Fewer means a quicker start.";
        internal const string PropMaxHelp = "How many recent buffer readings to average. More gives a smoother but slower response.";
        internal const string FFMinHelp = "How many readings to collect before estimating the difference in clock speeds.";
        internal const string FFMaxHelp = "How many recent readings to use for the clock estimate. More can give a steadier estimate but takes longer.";
        internal const string AlphaHelp = "How much weight to give each new clock estimate. Smaller values smooth out short changes.";

        [DisplayName("Feedback gain"), Description(GainHelp)] public double Gain { get; set; } = 0.000004;
        [DisplayName("Slew (ms)"), Description(SlewHelp)] public double Slew { get; set; } = 3;
        [DisplayName("Proportional minimum"), Description(PropMinHelp)] public int PropMin { get; set; } = 4096;
        [DisplayName("Proportional maximum"), Description(PropMaxHelp)] public VacWindow PropMax { get; set; } = VacWindow.N16384;
        [DisplayName("Feed-forward minimum"), Description(FFMinHelp)] public int FFMin { get; set; } = 4096;
        [DisplayName("Feed-forward maximum"), Description(FFMaxHelp)] public VacWindow FFMax { get; set; } = VacWindow.N262144;
        [DisplayName("Feed-forward alpha"), Description(AlphaHelp)] public double Alpha { get; set; } = 0.01;
        [DisplayName("Force ratio"), Description("Leave at 0 for automatic clock matching. Any other value fixes the ratio and disables clock optimisation.")] public double Ratio { get; set; }

        public override string ToString() { return Ratio == 0 ? "Adaptive" : "Fixed"; }

        internal bool Valid()
        {
            return Gain > 0 && Gain <= 1 && Slew >= 0 && Slew <= 10000 &&
                Alpha >= 0 && Alpha <= 1 && (Ratio == 0 || (Ratio >= 0.98 && Ratio <= 1.02)) &&
                Enum.IsDefined(typeof(VacWindow), PropMax) && Enum.IsDefined(typeof(VacWindow), FFMax) &&
                PropMin >= 1 && PropMin <= (int)PropMax && FFMin >= 256 && FFMin <= (int)FFMax;
        }

        internal bool CheckWindow(int minimum, bool repair)
        {
            if (FFMin >= minimum) return true;
            if (!repair) return false;
            FFMin = minimum;
            if ((int)FFMax < minimum) FFMax = (VacWindow)minimum;
            return true;
        }

        internal double[] Values()
        {
            return new[] { Gain, Slew / 1000, PropMin, (int)PropMax, FFMin, (int)FFMax, Alpha, Ratio };
        }
    }

    internal sealed class VacPath
    {
        public VacGate When { get; set; }
        public int Gain { get; set; }
        public int Pan { get; set; }
        public VacChannels Channels { get; set; }
    }

    internal sealed class VacCable
    {
        [Browsable(false)] public string Name { get; set; }
        [Browsable(false)] public bool Enabled { get; set; }
        [Browsable(false)] public bool Matrix { get; set; }
        [Browsable(false)] public VacDirection Direction { get; set; }
        [Browsable(false)] public VacFormat Format { get; set; }
        [Browsable(false)] public string Host { get; set; } = "";
        [Browsable(false)] public string Input { get; set; } = "";
        [Browsable(false)] public string Output { get; set; } = "";
        [Browsable(false)] public int Rate { get; set; } = 48000;
        [Browsable(false)] public int Block { get; set; } = 256;
        [Browsable(false)] public VacPath[] Paths { get; set; } = Enumerable.Range(0, 8).Select(i => new VacPath()).ToArray();

        // MW0LGE(ai) The property grid shows these descriptions when a setting is selected.
        internal const string RingHelp = "Audio held by Thetis to absorb timing changes. Smaller values can reduce delay but may cause gaps.";
        internal const string DriverHelp = "Delay requested from the audio driver. The driver may use a different value.";

        [Category("Levels"), DisplayName("Output gain (dB)"), Description("Adjust the level of the outgoing audio mix. Zero keeps the original level.")] public int RXGain { get; set; }
        [Category("Levels"), DisplayName("TX gain (dB)"), Description("Adjust audio from this cable before transmit processing. Zero keeps the original level.")] public int TXGain { get; set; }
        [Category("Levels"), DisplayName("Combine TX input to mono"), Description("Mix the left and right input channels into one signal at their average level.")] public bool Combine { get; set; }
        [Category("Devices"), DisplayName("Swap IQ"), Description("Exchange the two sample channels if the spectrum in the other program appears reversed.")] public bool SwapIQ { get; set; }
        [Category("Devices"), DisplayName("Exclusive input (WASAPI)"), Description("Give Thetis sole use of this input device. Other programs may be unable to record from it.")] public bool ExclusiveIn { get; set; }
        [Category("Devices"), DisplayName("Exclusive output (WASAPI)"), Description("Give Thetis sole use of this output device. Other programs may be unable to play through it.")] public bool ExclusiveOut { get; set; }
        [Category("Latency (ms)"), DisplayName("Input buffer"), Description(RingHelp + " Use -1 for the device default.")] public int InLatency { get; set; } = -1;
        [Category("Latency (ms)"), DisplayName("Output buffer"), Description(RingHelp + " Use -1 for the device default.")] public int OutLatency { get; set; } = -1;
        [Category("Latency (ms)"), DisplayName("PortAudio input"), Description(DriverHelp + " Use -1 for the device default.")] public int PAIn { get; set; } = -1;
        [Category("Latency (ms)"), DisplayName("PortAudio output"), Description(DriverHelp + " Use -1 for the device default.")] public int PAOut { get; set; } = -1;
        [Category("Clock matching"), DisplayName("To VAC"), Description("Expand to adjust clock matching for audio going from Thetis to the device.")] public VacClock OutClock { get; set; } = new VacClock();
        [Category("Clock matching"), DisplayName("From VAC"), Description("Expand to adjust clock matching for audio coming from the device into Thetis.")] public VacClock InClock { get; set; } = new VacClock();

        internal static VacCable Create(int id)
        {
            VacCable cable = new VacCable { Name = "VAC" + (id + 1), Matrix = id >= 2,
                Direction = id < 2 ? VacDirection.Duplex : VacDirection.Output };
            cable.Paths[id == 1 ? 2 : 0].When = VacGate.RX;
            if (id == 0) cable.Paths[1].When = VacGate.RX;
            return cable;
        }

        // MW0LGE(ai) An automatic cable can still have old, inactive microphone routes.
        internal VacCable Duplicate(int source, int id, int tx_af)
        {
            bool automatic = source < 2 && !Matrix;
            VacCable cable = automatic ? Create(source) : VacRouter.Copy(this);
            cable.Name = "VAC" + (id + 1);
            cable.Enabled = false;
            cable.Matrix = true;
            if (automatic)
            {
                // A custom cable snapshots the current split and monitor settings.
                if ((Audio.RX2Enabled && Audio.VFOBTX) != (source == 1))
                    foreach (VacPath path in cable.Paths)
                        if (path.When == VacGate.RX) path.When = VacGate.Both;
                // MW0LGE(ai) In receive the master AF slider shows RX volume. Use the saved TX level.
                if (source == 0 && Audio.MON && tx_af > 0)
                {
                    cable.Paths[3].When = VacGate.Both;
                    cable.Paths[3].Gain = Math.Max(-70, Math.Min(40, (int)Math.Round(20 * Math.Log10(tx_af / 100.0))));
                }
            }
            return cable;
        }

        // MW0LGE(ai) Thetis delivers 750 DSP blocks/second. Keep a full device period
        // plus clock drift in WDSP's feed-forward window, in either direction.
        internal int MinimumWindow()
        {
            double blocks = 750.0 * Block / Rate;
            double period = Math.Max(blocks, 1.0 / blocks);
            int minimum = 256;
            while (minimum <= 1.05 * period) minimum *= 2;
            return minimum;
        }

        internal bool CheckClocks(bool repair)
        {
            int minimum = MinimumWindow();
            if (Direction != VacDirection.Output && !InClock.CheckWindow(minimum, repair)) return false;
            if (Direction != VacDirection.Input && !OutClock.CheckWindow(minimum, repair)) return false;
            return true;
        }

        internal bool Valid(int id)
        {
            return !String.IsNullOrWhiteSpace(Name) && Name.Length <= 48 && !Name.Any(Char.IsControl) &&
                Host != null && Input != null && Output != null && Host.Length <= 256 && Input.Length <= 512 && Output.Length <= 512 &&
                Enum.IsDefined(typeof(VacDirection), Direction) && Enum.IsDefined(typeof(VacFormat), Format) &&
                (id >= 2 ? Matrix : (Direction == VacDirection.Duplex && Format == VacFormat.Audio)) &&
                VacRouter.Rates.Contains(Rate) && VacRouter.Blocks.Contains(Block) &&
                new[] { InLatency, OutLatency, PAIn, PAOut }.All(x => x >= -1 && x <= 1000) &&
                RXGain >= -70 && RXGain <= 40 && TXGain >= -70 && TXGain <= 40 &&
                OutClock != null && InClock != null && InClock.Valid() && OutClock.Valid() &&
                Paths != null && Paths.Length == 8 && Paths.All(p => p != null && p.Gain >= -70 && p.Gain <= 40 &&
                    p.Pan >= -100 && p.Pan <= 100 && Enum.IsDefined(typeof(VacGate), p.When) &&
                    Enum.IsDefined(typeof(VacChannels), p.Channels));
        }
    }

    internal sealed class VacLayout
    {
        public int TX { get; set; } = -1;
        public VacCable[] Cables { get; set; } = new VacCable[VacRouter.Count];
        public VacLayout()
        {
            Cables[0] = VacCable.Create(0);
            Cables[1] = VacCable.Create(1);
        }

        internal bool Valid()
        {
            if (Cables == null || Cables.Length != VacRouter.Count || Cables[0] == null || Cables[1] == null) return false;
            for (int i = 0; i < Cables.Length; ++i)
                if (Cables[i] != null && !Cables[i].Valid(i)) return false;
            return TX >= -2 && TX < Cables.Length && (TX < 0 || (Cables[TX] != null && Cables[TX].Direction != VacDirection.Output));
        }
    }

    internal static class VacRouter
    {
        internal const int Count = 16;
        internal const string Column = "VAC_Routing";
        // MW0LGE(ai) Display names only. Existing settings use the source positions.
        internal static readonly string[] Sources = { "RX1 Main", "RX1 Sub (MultiRX)", "RX2", "TX Monitor (Processed)",
            "Mic (Unprocessed)", "TX Input (Selected)", "Speaker Mix", "CW Sidetone (Software)", "RX1 IQ", "RX2 IQ" };
        internal static readonly int[] Rates = { 6000, 8000, 11025, 12000, 16000, 22050, 24000, 32000, 44100, 48000, 88200, 96000, 192000, 384000, 768000, 1536000 };
        internal static readonly int[] Blocks = { 8, 16, 32, 64, 128, 256, 512, 1024, 2048, 4096, 8192 };
        private static readonly string[] _status = new string[Count];
        // MW0LGE(ai) Never roll back a preview onto a replacement device, even in the same slot.
        private static readonly int[] _stream_generation = new int[Count];
        internal static int StreamGeneration(int id) => _stream_generation[id];
        internal static int ProfileGeneration { get; private set; }
        // MW0LGE(ai) Serialize control operations only. Audio callbacks never enter this monitor.
        internal static readonly object Sync = new object();
        private static readonly double[] _default_in = new double[Count];
        private static readonly double[] _default_out = new double[Count];
        internal static bool HasSession { get; private set; }
        private static volatile VacLayout _layout = new VacLayout();
        private static volatile bool _powered;
        private static volatile int _legacy_tx; // MW0LGE(ai) Follow the actual VFO/split choice for VOX.
        private static string _saved = "";
        private static readonly string _default = encode(new VacLayout());

        [DllImport("ChannelMaster.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern int OpenVacRoute(int id, int host, int input, int output, int rate, int size,
            int flags, double[] settings, int[] gate, double[] gains);
        [DllImport("ChannelMaster.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern void CloseVacRoute(int id);
        [DllImport("ChannelMaster.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern void SetVacTX(int id);
        [DllImport("ChannelMaster.dll", CallingConvention = CallingConvention.Cdecl)]
        internal static extern void SetVacRequested(int id, int enabled);
        [DllImport("ChannelMaster.dll", CallingConvention = CallingConvention.Cdecl)]
        internal static extern void SetVacState(int tx, int second);

        // MW0LGE(ai) Earlier 1.05 builds have grouped counters but no timings.
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr GetModuleHandle(string name);
        [DllImport("kernel32.dll", ExactSpelling = true)]
        private static extern IntPtr GetProcAddress(IntPtr module, string name);

        // MW0LGE(ai) Earlier builds still support statistics and manual presets.
        internal static bool HasVacProgress() => HasVacTiming() &&
            GetProcAddress(GetModuleHandle("ChannelMaster.dll"), "VacRouteProgress") != IntPtr.Zero;

        [DllImport("ChannelMaster.dll", CallingConvention = CallingConvention.Cdecl)]
        internal static extern int VacRouteProgress(int id, int source, out uint reads, out uint written_at,
            out double events, out double period);

        internal static bool HasVacTiming()
        {
            IntPtr module = GetModuleHandle("ChannelMaster.dll");
            return module != IntPtr.Zero && GetProcAddress(module, "VacStreamTiming") != IntPtr.Zero &&
                GetProcAddress(module, "VacRouteTiming") != IntPtr.Zero;
        }

        [DllImport("ChannelMaster.dll", CallingConvention = CallingConvention.Cdecl)]
        internal static extern int VacRouteStatsGroup(int id, int source, out int under, out int over, out double var,
            out int ring, out int fill, out int drops, out int partner, int reset);
        [DllImport("ChannelMaster.dll", CallingConvention = CallingConvention.Cdecl)]
        internal static extern int VacRouteTiming(int id, int source, out int under, out int over, out double var,
            out int ring, out int fill, out int drops, out int partner, int reset, [Out] double[] ms); // MW0LGE(ai)
        [DllImport("ChannelMaster.dll", CallingConvention = CallingConvention.Cdecl)]
        internal static extern int VacStreamTiming(int id, out double input_ms, out double output_ms, out double load,
            out double gap_ms, out int late, int reset);

        [DllImport("ChannelMaster.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern int UpdateVacRoute(int id, int flags, double[] settings, int[] gate, double[] gains);
        [DllImport("ChannelMaster.dll", CallingConvention = CallingConvention.Cdecl)]
        internal static extern int VacDriverStats(int id, out int under, out int over, int reset);

        internal static VacLayout Layout { get { return _layout; } }
        internal static int AutomaticTX { get { return _legacy_tx; } } // MW0LGE(ai) VAC signal flow preview.
        internal static string Saved { get { return _saved; } }
        internal static int AntiVoxMask(bool vac1, bool vac2)
        {
            int mask = 0;
            for (int i = 0; i < Count; ++i)
            {
                VacCable cable = _layout.Cables[i];
                if (cable == null || !(i == 0 ? vac1 : i == 1 ? vac2 : cable.Enabled)) continue;
                if (_powered && _status[i] != "Running") continue;
                if (!cable.Matrix) { mask |= i == 0 ? 3 : 4; continue; }
                if (cable.Format != VacFormat.Audio || cable.Direction == VacDirection.Input ||
                    (i == 0 && Audio.VACOutputIQ) || (i == 1 && Audio.VAC2OutputIQ)) continue;
                if ((cable.Paths[6].When & VacGate.RX) != 0) mask |= 7;
                for (int j = 0; j < 3; ++j)
                    if ((cable.Paths[j].When & VacGate.RX) != 0) mask |= 1 << j;
            }
            return mask;
        }

        internal static bool NeedsTransmitPermission(int id)
        {
            VacCable cable = _layout.Cables[id];
            return cable != null && (id == _layout.TX || (id >= 2 && cable.Direction != VacDirection.Output) ||
                (cable.Matrix && cable.Paths.Skip(3).Any(p => p.When != VacGate.Off)));
        }

        internal static void SetLegacyTX(int id)
        {
            cmaster.SetTXVAC(0, id);
            _legacy_tx = id;
        }

        internal static bool Transmitting(Console console)
        {
            return Audio.MOX || (console != null && console.MOX);
        }

        // MW0LGE(ai) VOX is detected before mic gain/mute. Preserve the original automatic split rules.
        internal static bool AllowVox(bool muted, bool vac1, bool vac2, bool mic_bypass)
        {
            if (!muted) return true;
            int tx = _layout.TX;
            if (tx == -1) tx = _legacy_tx;
            if (tx < 0 || mic_bypass || Audio.VACBypass) return false;
            return (tx == 0 ? vac1 : tx == 1 ? vac2 : Enabled(tx)) && _status[tx] == "Running";
        }

        internal static bool BypassApplies(bool legacy) { return _layout.TX == -1 ? legacy : _layout.TX >= 0; }
        internal static bool UsesVac { get { return _layout.TX == -1 ? Audio.VACEnabled : _layout.TX >= 0; } }
        internal static event Action Changed;
        internal static bool Enabled(int id)
        {
            return id == 0 ? Audio.VACEnabled : id == 1 ? Audio.VAC2Enabled : _layout.Cables[id]?.Enabled == true;
        }

        internal static string Status(int id)
        {
            if (!Enabled(id)) return "Off";
            if (!_powered) return "Standby";
            return _status[id] ?? "Stopped";
        }

        private static string encode(object value) { return JsonConvert.SerializeObject(value); }
        internal static T Copy<T>(T value) { return JsonConvert.DeserializeObject<T>(encode(value)); }

        internal static void Load()
        {
            string entry = DB.GetVars("VacRouting").FirstOrDefault(v => v.StartsWith("Layout/"));
            HasSession = entry != null;
            restore(entry == null ? "" : entry.Substring(7), false);
        }

        internal static bool ChangesRouting(DataRow row)
        {
            return row.Table.Columns.Contains(Column) && row[Column].ToString() != _saved;
        }

        internal static void Profile(DataRow row)
        {
            ++ProfileGeneration; // MW0LGE(ai) Profiles may have identical routing JSON.
            if (row.Table.Columns.Contains(Column)) restore(row[Column].ToString(), true);
        }

        private static void restore(string json, bool save)
        {
            if (json == _saved) return;
            try
            {
                VacLayout layout = String.IsNullOrEmpty(json) ? new VacLayout() :
                    JsonConvert.DeserializeObject<VacLayout>(json, new JsonSerializerSettings { MaxDepth = 12 });
                if (layout == null || !layout.Valid()) throw new JsonException();
                Apply(layout, save);
            }
            catch (JsonException)
            {
                LogTool.AddLogEntry("Invalid VAC routing settings. Existing routing retained.");
            }
        }

        // MW0LGE(ai) Select the input before radio data starts, open extra devices once it is flowing.
        internal static void Prepare()
        {
            lock (Sync)
            {
                SetVacState(Audio.MOX ? 1 : 0, Audio.RX2Enabled ? 1 : 0);
                SetVacTX(_layout.TX);
                if (Audio.console != null) cmaster.CMSetTXAPanelGain1(WDSP.id(1, 0));
            }
        }

        internal static void Power(bool on)
        {
            lock (Sync)
            {
                if (on == _powered) return;
                _powered = on;
                if (on) Prepare();
                for (int i = 2; i < Count; ++i)
                {
                    if (_layout.Cables[i]?.Enabled != true) continue;
                    if (on) start(i);
                    else stop(i);
                }
                refreshAntiVox();
            }
            Changed?.Invoke();
        }

        private static void refreshAntiVox()
        {
            if (_powered && Audio.console != null) cmaster.CMSetAntiVoxSourceWhat();
        }

        internal static void LegacyStopped(int id)
        {
            _status[id] = null;
        }

        internal static void CheckDevices()
        {
            if (!_powered || !System.Threading.Monitor.TryEnter(Sync)) return;
            try
            {
                bool changed = false;
                for (int i = 0; i < Count; ++i)
                {
                    if (_status[i] != "Running" || VacDriverStats(i, out _, out _, 0) > 0) continue;
                    if (i < 2) ivac.StopAudioIVAC(i);
                    else stop(i);
                    _status[i] = "Disconnected";
                    LogTool.AddLogEntry("VAC" + (i + 1) + " stopped. Check the audio device and re-enable the cable.");
                    changed = true;
                }
                if (changed) refreshAntiVox();
            }
            finally { System.Threading.Monitor.Exit(Sync); }
        }

        // Only PortAudio stream parameters require a driver restart.
        private static bool sameStream(VacCable a, VacCable b)
        {
            return a.Direction == b.Direction && a.Host == b.Host && a.Rate == b.Rate && a.Block == b.Block &&
                (a.Direction == VacDirection.Output || (a.Input == b.Input && a.PAIn == b.PAIn && a.ExclusiveIn == b.ExclusiveIn)) &&
                (a.Direction == VacDirection.Input || (a.Output == b.Output && a.PAOut == b.PAOut && a.ExclusiveOut == b.ExclusiveOut));
        }

        internal static void Apply(VacLayout next, bool save = true)
        {
            lock (Sync)
            {
                if (!next.Valid()) throw new ArgumentException("Check VAC levels, latency, clock settings and TX source.");
                // MW0LGE(ai) Keep old profiles usable if they contain a window that is too short.
                for (int i = 2; i < Count; ++i) next.Cables[i]?.CheckClocks(true);
                string json = encode(next);
                VacLayout old = _layout;
                _layout = next;
                _saved = json == _default ? "" : json;
                if (save)
                {
                    DB.SaveVars("VacRouting", new List<string> { "Layout/" + _saved });
                    HasSession = true;
                }
                if (_powered)
                {
                    // Release all changing endpoints before acquiring any, including exclusive device swaps.
                    bool[] reopen = new bool[Count];
                    bool[] update = new bool[Count];
                    for (int i = 0; i < Count; ++i)
                    {
                        VacCable before = old.Cables[i];
                        VacCable after = next.Cables[i];
                        if (encode(before) == encode(after)) continue;
                        if (i < 2)
                        {
                            if (!Enabled(i) || (i == 0 ? Audio.VACOutputIQ : Audio.VAC2OutputIQ)) continue;
                            if (before.Matrix == after.Matrix)
                            {
                                update[i] = after.Matrix && _status[i] == "Running";
                                continue;
                            }
                            if (i == 0) Audio.EnableVAC1(false);
                            else Audio.EnableVAC2(false);
                            reopen[i] = true;
                        }
                        else if (before?.Enabled == true && after?.Enabled == true &&
                                 _status[i] == "Running" && sameStream(before, after))
                            update[i] = true;
                        else
                        {
                            if (before?.Enabled == true) stop(i);
                            reopen[i] = after?.Enabled == true;
                        }
                    }
                    for (int i = 0; i < Count; ++i)
                    {
                        if (update[i])
                        {
                            if (i < 2) open(i, 0, 0, 0, 0, 0, 0, new double[22], true);
                            else start(i, true);
                        }
                        if (!reopen[i]) continue;
                        if (i == 0) Audio.EnableVAC1(true);
                        else if (i == 1) Audio.EnableVAC2(true);
                        else start(i);
                    }
                    SetVacTX(next.TX);
                    if (old.TX != next.TX && Audio.console != null) cmaster.CMSetTXAPanelGain1(WDSP.id(1, 0));
                    refreshAntiVox();
                }
            }
            Changed?.Invoke();
        }

        internal static bool EnableOnUI(Console console, int id, bool? enabled)
        {
            if (console.IsDisposed || !console.IsHandleCreated || id < 0 || id >= Count) return false;
            if (console.InvokeRequired)
                return (bool)console.Invoke(new Func<bool>(() => EnableOnUI(console, id, enabled)));
            if (Transmitting(console)) return false;
            if (id >= 2) return Enable(id, enabled ?? !Enabled(id));
            if (console.IsSetupFormNull) return false;
            bool value = enabled ?? !Enabled(id);
            if (id == 0) console.SetupForm.VACEnable = value;
            else console.SetupForm.VAC2Enable = value;
            return true;
        }

        internal static bool Enable(int id, bool enabled)
        {
            lock (Sync)
            {
                if (id < 2 || id >= Count || _layout.Cables[id] == null || Audio.MOX) return false;
                if (Enabled(id) == enabled)
                {
                    if (_powered && enabled && _status[id] != "Running")
                    {
                        stop(id);
                        start(id);
                        refreshAntiVox();
                        Changed?.Invoke();
                    }
                    return true;
                }
                VacLayout next = Copy(_layout);
                next.Cables[id].Enabled = enabled;
                Apply(next);
                return true;
            }
        }

        private static void stop(int id)
        {
            CloseVacRoute(id);
            _status[id] = null;
        }

        private static int device(int host, string name, bool input, out double latency)
        {
            latency = 0;
            int found = -1;
            int count = PA19.PA_GetHostApiInfo(host).deviceCount;
            for (int i = 0; i < count; ++i)
            {
                int index = PA19.PA_HostApiDeviceIndexToDeviceIndex(host, i);
                if (index < 0) continue;
                PA19.PaDeviceInfo dev = PA19.PA_GetDeviceInfo(index);
                if (dev.name != name || (input ? dev.maxInputChannels < 1 : dev.maxOutputChannels < 2)) continue;
                if (found >= 0) throw new InvalidOperationException("Duplicate device name");
                found = i;
                latency = input ? dev.defaultLowInputLatency : dev.defaultLowOutputLatency;
            }
            if (found < 0) throw new InvalidOperationException(input ? "Input unavailable" : "Output unavailable");
            return found;
        }

        private static double latency(int ms, double fallback) { return ms < 0 ? fallback : ms / 1000.0; }
        private static double scale(int db) { return Math.Pow(10.0, db / 20.0); }

        // MW0LGE(ai) Commit just the verified extra cable. Reopening it here could fail or change its timing.
        internal static void AcceptPreview(int id, VacCable cable)
        {
            VacLayout next = Copy(_layout);
            next.Cables[id] = cable;
            if (!next.Valid()) throw new InvalidOperationException("Check the VAC settings.");
            string json = encode(next);
            DB.SaveVars("VacRouting", new List<string> { "Layout/" + json });
            _saved = json;
            _layout = next;
            HasSession = true;
            Changed?.Invoke();
        }

        internal static void StopPreview(int id)
        {
            if (id < 2) ivac.StopAudioIVAC(id);
            else stop(id);
            _status[id] = "Stopped";
            refreshAntiVox();
        }

        // MW0LGE(ai) Trial the selected cable in memory. Never publish trial values in Layout or Saved.
        internal static void Preview(int id, VacCable trial, bool restart)
        {
            lock (Sync)
            {
                if (!_powered || !Enabled(id)) return;
                if (id < 2) Audio.PreviewVacLatency(id, trial);
                else
                {
                    if (restart) stop(id);
                    start(id, !restart, trial);
                }
                refreshAntiVox();
            }
        }

        private static void start(int id, bool update = false, VacCable trial = null)
        {
            VacCable cable = trial ?? _layout.Cables[id];
            try
            {
                // MW0LGE(ai) Live level and routing changes keep the device and its original defaults.
                int host = -1, input = -1, output = -1;
                if (!update)
                {
                    ++_stream_generation[id]; // MW0LGE(ai)
                    host = Audio.GetPAHosts().IndexOf(cable.Host);
                    if (host < 0) throw new InvalidOperationException("Driver unavailable");
                    _default_in[id] = _default_out[id] = 0;
                    if (cable.Direction != VacDirection.Output) input = device(host, cable.Input, true, out _default_in[id]);
                    if (cable.Direction != VacDirection.Input) output = device(host, cable.Output, false, out _default_out[id]);
                }
                double input_latency = _default_in[id], output_latency = _default_out[id];
                double[] settings = new[] { latency(cable.InLatency, input_latency), latency(cable.OutLatency, output_latency),
                    latency(cable.PAIn, input_latency), latency(cable.PAOut, output_latency), scale(cable.TXGain), scale(cable.RXGain) }
                    .Concat(cable.OutClock.Values()).Concat(cable.InClock.Values()).ToArray();
                int flags = (cable.ExclusiveIn ? 1 : 0) | (cable.ExclusiveOut ? 2 : 0) | (cable.Combine ? 4 : 0);
                int result = open(id, host, input, output, cable.Rate, cable.Block, flags, settings, update);
                if (result != 1) throw new InvalidOperationException(PA19.PA_GetErrorText(result) ?? "Device error");
                _status[id] = "Running";
            }
            catch (InvalidOperationException ex)
            {
                _status[id] = ex.Message;
                LogTool.AddLogEntry("VAC" + (id + 1) + " " + ex.Message);
            }
        }

        internal static bool StartLegacy(int id, bool iq, double[] tuning)
        {
            ++_stream_generation[id]; // MW0LGE(ai)
            int result = 1;
            if (_layout.Cables[id].Matrix && !iq)
            {
                double[] settings = new double[22];
                Array.Copy(tuning, 0, settings, 6, tuning.Length);
                result = open(id, 0, 0, 0, 48000, 256, 0, settings);
            }
            if (result == 1) result = ivac.StartAudioIVAC(id);
            if (result != 1) CloseVacRoute(id);
            _status[id] = result == 1 ? "Running" : "Device error";
            refreshAntiVox();
            return result == 1;
        }

        private static int open(int id, int host, int input, int output, int rate, int size, int flags, double[] settings, bool update = false)
        {
            VacCable cable = _layout.Cables[id];
            int[] gates = new int[Sources.Length];
            double[] gains = new double[Sources.Length * 2];
            if (cable.Format == VacFormat.Audio)
            {
                for (int j = 0; j < cable.Paths.Length; ++j)
                {
                    VacPath p = cable.Paths[j];
                    gates[j] = (int)p.When | ((int)p.Channels << 8);
                    double gain = scale(p.Gain);
                    gains[2*j] = gain * Math.Min(1, 1 - p.Pan / 100.0);
                    gains[2*j+1] = gain * Math.Min(1, 1 + p.Pan / 100.0);
                }
            }
            else
            {
                int j = cable.Format == VacFormat.RX1_IQ ? 8 : 9;
                gates[j] = 3;
                gains[2*j] = 1;
                gains[2*j+1] = cable.SwapIQ ? -1 : 1;
            }
            if (update) return UpdateVacRoute(id, flags, settings, gates, gains);
            return OpenVacRoute(id, host, input, output, rate, size, flags, settings, gates, gains);
        }
    }
}
