/*  VacEditor.cs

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

// MW0LGE(ai) Edit a detached copy. No live routing changes until OK.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Thetis
{
    internal sealed partial class VacEditor : Form
    {
        private readonly VacCable _cable;
        private readonly int _id;
        private readonly bool _selected_tx;

        public VacEditor()
        {
            InitializeComponent();
        }

        internal VacEditor(int id, VacCable cable, bool selected_tx) : this()
        {
            _id = id;
            _cable = cable;
            _selected_tx = selected_tx;
            Text = "VAC" + (id + 1) + " routing";
            _name.Text = cable.Name;
            _matrix.Checked = cable.Matrix;
            _enabled.Checked = cable.Enabled;
            _matrix.Visible = id < 2;
            _enabled.Visible = id >= 2;
            ok.Click += (s, e) => save();
            // MW0LGE(ai) Explain the controls without changing the cable being edited.
            const string name_tip = "Give this cable a name you recognise. Its VAC number stays the same.";
            _help.SetToolTip(lblName, name_tip);
            _help.SetToolTip(_name, name_tip);
            _help.SetToolTip(_matrix, "Use the mix on Sources. Untick to follow the original VAC settings again. IQ output overrides the mix.");
            _help.SetToolTip(_enabled, "Start this cable when the radio is on. Untick to keep its settings without using the device.");
            _help.SetToolTip(ok, "Save these changes. Changing a device or buffer can briefly interrupt audio.");
            _help.SetToolTip(cancel, "Close without changing this cable.");

            if (id >= 2)
            {
                deviceTip(lblDirection, _direction, "Output sends audio from Thetis. Input brings audio into Thetis. Duplex does both.");
                deviceTip(lblHost, _host, "Choose the Windows audio system to use. This determines which devices appear below.");
                deviceTip(lblInput, _input, "Audio enters Thetis from this device. Choose this cable under Transmit input to use it for TX.");
                deviceTip(lblOutput, _output, "Thetis sends the mix or IQ samples to this device. Choose the matching recording input in the other program.");
                deviceTip(lblFormat, _format, "Audio uses the mix on Sources. IQ sends raw samples from one receiver instead, using both channels.");
                deviceTip(lblRate, _rate, "Number of samples per second. Choose a rate supported by the device and the program at the other end.");
                deviceTip(lblBlock, _block, "How much audio the driver handles at a time. Smaller blocks can reduce delay. Try a larger block if you hear clicks.");
                _direction.DataSource = Enum.GetValues(typeof(VacDirection));
                _direction.SelectedItem = cable.Direction;
                _format.DataSource = Enum.GetValues(typeof(VacFormat));
                _format.SelectedItem = cable.Format;
                _rate.Items.AddRange(VacRouter.Rates.Cast<object>().ToArray());
                _block.Items.AddRange(VacRouter.Blocks.Cast<object>().ToArray());
                _rate.SelectedItem = cable.Rate;
                _block.SelectedItem = cable.Block;
                choose(_host, Audio.GetPAHosts().Cast<string>().ToList(), cable.Host, false);
                devicesForHost();
                _host.SelectionChangeCommitted += (s, e) => devicesForHost();
                _direction.SelectedIndexChanged += (s, e) => updateMode();
                _format.SelectedIndexChanged += (s, e) => updateMode();
            }
            else
            {
                // MW0LGE(ai) Original VACs use their existing Setup pages for devices and levels.
                _tabs.TabPages.Remove(devices);
                _tabs.TabPages.Remove(advanced);
                devices.Dispose();
                advanced.Dispose();
                lblSources.Text = "Use the original VAC tab for devices, latency, levels and IQ. IQ overrides this matrix.\r\n" + lblSources.Text;
            }
            // MW0LGE(ai) Keep dropdown edits as enum values when the grid commits the displayed text.
            colWhen.ValueType = typeof(VacGate);
            colWhen.DataSource = Enum.GetValues(typeof(VacGate));
            colChannels.ValueType = typeof(VacChannels);
            colChannels.DataSource = Enum.GetValues(typeof(VacChannels));
            for (int j = 0; j < cable.Paths.Length; j++)
            {
                VacPath path = cable.Paths[j];
                int row = _paths.Rows.Add(VacRouter.Sources[j], path.When, path.Gain.ToString(), path.Pan.ToString(), path.Channels);
                DataGridViewCellCollection cells = _paths.Rows[row].Cells;
                foreach (DataGridViewCell cell in cells) cell.ToolTipText = cell.OwningColumn.ToolTipText;
                cells[0].ToolTipText = VacPanel.SourceTips[j];
                cells[5].ToolTipText += "\n" + VacPanel.SourceTips[j];
            }
            // MW0LGE(ai) Keep a saved RX or Both selection valid, including copies of automatic VAC1.
            DataGridViewComboBoxCell monitor = (DataGridViewComboBoxCell)_paths.Rows[3].Cells[1];
            VacGate saved = (VacGate)monitor.Value;
            monitor.DataSource = saved == VacGate.RX || saved == VacGate.Both
                ? new[] { VacGate.Off, VacGate.TX, saved } : new[] { VacGate.Off, VacGate.TX };
            monitor.ToolTipText = "Use TX for processed audio. Older RX and Both routes can also carry the software CW sidetone during receive.";

            // MW0LGE(ai) Preview the grid as edited. Neither tab writes to the running mixer.
            _help.SetToolTip(_flow, "Follow the arrows from each source to the cable. Receive is on the left and transmit on the right.\nNOW shows the current radio state. The diagram previews your settings, even if the cable is disabled.");
            _flow.Paint += drawFlow;
            _tabs.Deselecting += (s, e) => { if (e.TabPage == routing && !_paths.EndEdit()) e.Cancel = true; };
            // MW0LGE(ai) Keep the existing status checks, but only repaint a changed diagram.
            (bool, bool, bool, bool, bool, bool, bool, string) last_flow = default;
            void refresh(bool entering = false)
            {
                _timer.Enabled = routing.Visible || flow.Visible;
                if (_timer.Enabled) updateAvailability();
                if (!flow.Visible) return;
                (bool, bool MOX, bool RX2Enabled, bool VFOBTX, bool MON, bool, bool, string) state =
                    (Audio.console?.PowerOn == true, Audio.MOX, Audio.RX2Enabled, Audio.VFOBTX, Audio.MON,
                    id < 2 && VacRouter.Enabled(id), id == 0 ? Audio.VACOutputIQ : id == 1 && Audio.VAC2OutputIQ, flowInput());
                if (entering || state != last_flow) _flow.Invalidate();
                last_flow = state;
            }
            _timer.Tick += (s, e) => refresh();
            routing.VisibleChanged += (s, e) => refresh();
            flow.VisibleChanged += (s, e) => refresh(true);
            _name.TextChanged += (s, e) => _flow.Invalidate();
            _enabled.CheckedChanged += (s, e) => _flow.Invalidate();
            if (id >= 2)
            {
                _advanced.SelectedObject = cable;
                // MW0LGE(ai) Show the property description on hover as well as on selection.
                foreach (Control view in _advanced.Controls)
                    view.MouseMove += (s, e) =>
                    {
                        if (e.Button != MouseButtons.None) return;
                        Point point = view.PointToScreen(e.Location);
                        string tip = view.AccessibilityObject.HitTest(point.X, point.Y)?.Description ?? "";
                        if (_help.GetToolTip(view) != tip) _help.SetToolTip(view, tip);
                    };
            }
            _matrix.CheckedChanged += (s, e) => { updateMode(); _flow.Invalidate(); };
            Shown += (s, e) => updateMode();
        }

        // MW0LGE(ai) Report source availability without changing the user's routing or polling the audio stream.
        private void updateAvailability()
        {
            Console console = Audio.console;
            if (console == null || console.IsDisposed || console.Disposing) return;

            bool rx2 = console.RX2Enabled;
            bool tx_b = Audio.VFOBTX && rx2;
            bool ps_10e = HardwareSpecific.Model == HPSDRModel.ANAN10E && console.psform?.PSEnabled == true;
            bool rx1_on_tx = console.FullDuplex || (tx_b && !console.MuteRX1OnVFOBTX && !ps_10e);
            bool rx2_on_tx = console.FullDuplex || (!tx_b && !console.MuteRX2OnVFOATX && !ps_10e);
            void receiver(int row, int rx, int sub, bool on_tx)
            {
                if (console.radio?.GetDSPRX(rx, sub).RXOutputGain == 0) availability(row, "Muted or volume at zero", VacGate.Both);
                else if (on_tx) availability(row, "RX and TX");
                else availability(row, "RX only (muted on TX)", VacGate.TX);
            }
            receiver(0, 0, 0, rx1_on_tx);
            if (console.GetSubRX(1)) receiver(1, 0, 1, rx1_on_tx);
            else availability(1, "MultiRX is off", VacGate.Both);
            if (rx2) receiver(2, 1, 0, rx2_on_tx);
            else availability(2, "RX2 is off", VacGate.Both);

            bool cw = Audio.TXDSPMode == DSPMode.CWL || Audio.TXDSPMode == DSPMode.CWU;
            string tone_issue = !cw ? "Requires CW mode" : !console.CWSidetones ? "Sidetone is off" :
                !console.CWSWSidetone ? "Software sidetone is off" : console.QSKEnabled ? "QSK mutes software tone" :
                console.TXAF == 0 ? "Sidetone volume is zero" : null;
            string tone = tone_issue ?? "When keyed (RX or TX)";
            VacGate tone_unavailable = tone_issue == null ? VacGate.Off : VacGate.Both;
            availability(3, cw ? tone : "TX only", cw ? tone_unavailable : VacGate.RX);
            availability(4, "RX and TX (live mic)");
            int tx = selectedInput();
            string status = tx >= 0 && cmaster.TCIServer?.TxAudioActive != true ? VacRouter.Status(tx) : null;
            bool unavailable = status != null && status != "Running" && status != "Standby";
            availability(5, unavailable ? "VAC" + (tx + 1) + " input unavailable" : "RX and TX (selected input)",
                unavailable ? VacGate.Both : VacGate.Off);
            bool muted = Audio.MuteRX1 && (!rx2 || Audio.MuteRX2);
            bool rx_during_tx = (rx1_on_tx && !Audio.MuteRX1) || (rx2 && rx2_on_tx && !Audio.MuteRX2);
            if (muted && !Audio.MON) availability(6, "Receivers muted (MON off)", VacGate.Both);
            else if (Audio.MonitorVolume == 0) availability(6, "Speaker volume is zero", Audio.MOX ? VacGate.TX : VacGate.RX);
            else if (muted) availability(6, "Receivers muted (MON on)", VacGate.RX);
            else if (!rx_during_tx && !Audio.MON) availability(6, "RX only (MON off)", VacGate.TX);
            else availability(6, Audio.MON ? "Receiver mix and MON" : "Receiver mix (MON off)");
            availability(7, tone, tone_unavailable);
        }

        private void availability(int row, string text, VacGate unavailable = VacGate.Off)
        {
            DataGridViewCell cell = _paths.Rows[row].Cells[5];
            if (cell.Tag is VacGate previous && previous == unavailable && (string)cell.Value == text) return;
            if ((string)cell.Value != text) cell.Value = text;
            cell.Tag = unavailable;
            if (_flow.Visible) _flow.Invalidate();
        }

        // MW0LGE(ai) Automatic follows the split selection already sent to ChannelMaster.
        private static int selectedInput()
        {
            int tx = VacRouter.Layout.TX;
            if (Audio.VACBypass) return -2;
            if (tx != -1) return tx;
            int automatic = VacRouter.AutomaticTX;
            return VacRouter.Enabled(automatic) ? automatic : -2;
        }

        private static string flowInput()
        {
            if (cmaster.TCIServer?.TxAudioActive == true) return "TCI";
            int tx = selectedInput();
            string input = tx >= 0 ? "VAC" + (tx + 1) : Audio.WavePlayback ? "WAV" : "Mic / ASIO";
            if (Audio.VACBypass) return input + " (bypass)";
            return VacRouter.Layout.TX == -1 ? "Auto / " + input : input;
        }

        // MW0LGE(ai) IQ bypasses the audio matrix. Automatic VAC1/2 use the original split and MON rules.
        private VacGate flowGate(int source)
        {
            if (_id >= 2 && _direction.SelectedItem is VacDirection.Input) return VacGate.Off;
            bool iq1 = _id < 2 ? _id == 0 && Audio.VACOutputIQ : _format.SelectedItem is VacFormat.RX1_IQ;
            bool iq2 = _id < 2 ? _id == 1 && Audio.VAC2OutputIQ : _format.SelectedItem is VacFormat.RX2_IQ;
            if (iq1 || iq2) return source == (iq1 ? 8 : 9) ? VacGate.Both : VacGate.Off;
            if (source >= 8) return VacGate.Off;
            if (_id >= 2 || _matrix.Checked)
                return _paths.Rows[source].Cells[1].Value is VacGate gate ? gate : VacGate.Off;
            if (source == 3 && _id == 0 && Audio.MON) return VacGate.Both;
            if (_id == 0 ? source > 1 : source != 2) return VacGate.Off;
            return (Audio.RX2Enabled && Audio.VFOBTX) == (_id == 1) ? VacGate.RX : VacGate.Both;
        }

        private void drawFlow(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int w = _flow.ClientSize.Width, h = _flow.ClientSize.Height;
            int mid = w / 2, half = w / 7, pad = w / 32;
            int head = h / 9, step = (h - head * 3) / 8, output_y = h - head;
            if (step < 2 || pad < 2) return;
            bool automatic = _id < 2 && !_matrix.Checked;
            bool input_only = _id >= 2 && _direction.SelectedItem is VacDirection.Input;
            int iq = flowGate(8) != VacGate.Off ? 8 : flowGate(9) != VacGate.Off ? 9 : -1;
            bool enabled = _id < 2 ? VacRouter.Enabled(_id) : _enabled.Checked;
            string cable = "VAC" + (_id + 1);
            string alias = _name.Text.Trim();
            if (alias.Length > 0 && alias != cable) cable += "  /  " + alias;
            if (!enabled) cable += "  (disabled)";
            using (Font bold = new Font(Font, FontStyle.Bold))
            {
                void label(string text, int x, int y, int width, Color colour, bool strong = false)
                {
                    TextRenderer.DrawText(g, text, strong ? bold : Font, new Rectangle(x - width / 2, y - step / 2, width, step),
                        colour, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                        TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
                }

                if (input_only)
                {
                    label("Input only", mid, head, w, SystemColors.GrayText, true);
                    label(_input.Text.Length == 0 ? "Select an input device" : _input.Text, mid, h / 3, w - 2 * pad, ForeColor);
                    label("↓", mid, h / 3 + step, w, ForeColor);
                    label(cable, mid, h / 2, w - 2 * pad, ForeColor, true);
                    label(_selected_tx ? "Selected as the transmit input" : "Available as a transmit input", mid, h / 2 + step, w, ForeColor);
                    label("This cable has no output mix.", mid, output_y, w, SystemColors.GrayText);
                    return;
                }

                label(iq >= 0 ? "IQ output" : automatic ? "Automatic routing" : "Custom routing", mid, head / 2, 2 * half, ForeColor, true);
                int sourceY(int i) => i >= 8 ? head + 4 * step : head + i * step + step / 2;
                int start = iq < 0 ? 0 : iq, end = iq < 0 ? 8 : iq + 1;
                for (int i = start; i < end; ++i)
                {
                    bool routed = flowGate(i) != VacGate.Off;
                    int y = sourceY(i);
                    if (routed) g.FillRectangle(SystemBrushes.Control, mid - half, y - step / 2 + 1, half * 2, step - 2);
                    string name = i == 5 ? "TX Input · " + flowInput() : VacRouter.Sources[i];
                    label(name, mid, y, half * 2 - 4, routed ? ForeColor : SystemColors.GrayText, routed);
                }

                void side(VacGate state, int sign, string title, Color colour)
                {
                    int bus = sign < 0 ? pad : w - pad, edge = mid + sign * half;
                    int centre = (bus + edge) / 2, span = Math.Abs(bus - edge);
                    if (Audio.console?.PowerOn == true && Audio.MOX == (state == VacGate.TX)) title += "   •   NOW";
                    label(title, centre, head / 2, span, colour, true);
                    int first = -1, last = -1;
                    bool connected = false;
                    using (Pen pen = new Pen(colour, 2))
                    using (SolidBrush brush = new SolidBrush(colour))
                    {
                        // MW0LGE(ai) Static chevrons point away from the source and down towards the cable.
                        void arrows(int x, int y, bool down)
                        {
                            int size = Math.Max(3, pad / 5);
                            Point point(int along, int across) => down ? new Point(x + across, y + along) : new Point(x + sign * along, y + across);
                            System.Drawing.Drawing2D.SmoothingMode smoothing = g.SmoothingMode;
                            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                            for (int offset = -size; offset <= size; offset += 2 * size)
                            {
                                int tail = offset - size / 2;
                                g.DrawLines(pen, new[] { point(tail, -size), point(offset + size / 2, 0), point(tail, size) });
                            }
                            g.SmoothingMode = smoothing;
                        }

                        for (int i = start; i < end; ++i)
                        {
                            if ((flowGate(i) & state) == 0) continue;
                            int y = sourceY(i);
                            if (first < 0) first = y;
                            string detail = null;
                            bool silent = false;
                            if (i < 8)
                            {
                                DataGridViewCellCollection cells = _paths.Rows[i].Cells;
                                silent = cells[5].Tag is VacGate unavailable && (unavailable & state) != 0;
                                if (silent) detail = Convert.ToString(cells[5].Value);
                                else if (!automatic) detail = $"{cells[2].Value} dB   ·   {cells[4].Value}   ·   Pan {cells[3].Value}";
                            }
                            else if (i == 9 && !Audio.RX2Enabled) { silent = true; detail = "RX2 is off"; }
                            if (connected && y - last >= 2 * step) arrows(bus, (y + last) / 2, true);
                            last = y;
                            g.DrawLine(silent ? SystemPens.GrayText : pen, edge, y, bus, y);
                            g.FillEllipse(silent ? SystemBrushes.GrayText : brush, bus - 3, y - 3, 6, 6);
                            int width = detail == null ? 0 : Math.Min(span - pad * 2, TextRenderer.MeasureText(detail, Font).Width + 4);
                            if (!silent)
                            {
                                connected = true;
                                arrows(edge + sign * ((span - width) / 4), y, false);
                                g.FillRectangle(brush, edge - (sign > 0 ? 3 : 0), y - step / 2 + 1, 3, step - 2);
                            }
                            if (detail != null)
                            {
                                g.FillRectangle(SystemBrushes.Window, centre - width / 2, y - step / 2, width, step);
                                label(detail, centre, y, width, silent ? SystemColors.GrayText : colour);
                            }
                        }
                        if (first < 0) label("No sources", centre, sourceY(8), span, SystemColors.GrayText);
                        else
                        {
                            if (!connected) pen.Color = brush.Color = SystemColors.GrayText;
                            int tip = mid + sign * (w / 3 + 1);
                            g.DrawLine(pen, bus, first, bus, output_y);
                            if (connected) arrows(bus, (last + output_y) / 2, true);
                            g.DrawLine(pen, bus, output_y, tip, output_y);
                            int tail = tip + sign * pad / 2;
                            g.FillPolygon(brush, new[] { new Point(tip, output_y), new Point(tail, output_y - 5), new Point(tail, output_y + 5) });
                        }
                    }
                }

                side(VacGate.RX, -1, "Receive (RX)", Color.FromArgb(0, 108, 116));
                side(VacGate.TX, 1, "Transmit (TX)", Color.FromArgb(170, 71, 16));
                Rectangle output = new Rectangle(mid - w / 3, output_y - step, 2 * (w / 3), 2 * step);
                g.FillRectangle(SystemBrushes.Control, output);
                g.DrawRectangle(SystemPens.ControlDark, output);
                label(cable, mid, output_y - step / 2, output.Width - pad, ForeColor, true);
                string destination = _id < 2 ? "Output device set on the VAC" + (_id + 1) + " tab" :
                    _output.Text.Length > 0 ? _output.Text : "No output device selected";
                label(destination, mid, output_y + step / 2, output.Width - pad, SystemColors.WindowText);
            }
        }

        private void updateMode()
        {
            if (_id < 2) { _paths.Enabled = _matrix.Checked; return; }
            if (!(_direction.SelectedItem is VacDirection direction)) return;
            _input.Enabled = direction != VacDirection.Output;
            _format.Enabled = _output.Enabled = direction != VacDirection.Input;
            _paths.Enabled = _output.Enabled && _format.SelectedItem is VacFormat format && format == VacFormat.Audio;
        }

        private void deviceTip(Label label, Control control, string tip)
        {
            _help.SetToolTip(label, tip);
            _help.SetToolTip(control, tip);
        }

        // MW0LGE(ai) Keep the saved name even when disconnected. Only sort devices, never drivers.
        private static void choose(ComboBox box, List<string> names, string current, bool sort = true)
        {
            if (current.Length > 0 && !names.Contains(current)) names.Add(current);
            box.Items.Clear();
            box.Items.AddRange(sort ? names.OrderBy(name => name, PADeviceInfo.NameOrder).ToArray() : names.ToArray());
            box.SelectedItem = current;
        }

        private void devicesForHost()
        {
            List<string> inputs = new List<string>();
            List<string> outputs = new List<string>();
            int index = Audio.GetPAHosts().IndexOf(_host.Text);
            if (index >= 0)
            {
                int count = PA19.PA_GetHostApiInfo(index).deviceCount;
                for (int i = 0; i < count; ++i)
                {
                    int dev = PA19.PA_HostApiDeviceIndexToDeviceIndex(index, i);
                    if (dev < 0) continue;
                    PA19.PaDeviceInfo info = PA19.PA_GetDeviceInfo(dev);
                    if (info.maxInputChannels > 0) inputs.Add(info.name);
                    if (info.maxOutputChannels >= 2) outputs.Add(info.name);
                }
            }
            bool same_host = _host.Text == _cable.Host;
            choose(_input, inputs, same_host ? _cable.Input : "");
            choose(_output, outputs, same_host ? _cable.Output : "");
        }

        private void save()
        {
            if (!_paths.EndEdit()) return;
            _cable.Name = _name.Text.Trim();
            if (_id < 2) _cable.Matrix = _matrix.Checked;
            else
            {
                _cable.Enabled = _enabled.Checked;
                _cable.Direction = (VacDirection)_direction.SelectedItem;
                _cable.Format = (VacFormat)_format.SelectedItem;
                _cable.Host = _host.Text;
                _cable.Input = _input.Text;
                _cable.Output = _output.Text;
                _cable.Rate = (int)_rate.SelectedItem;
                _cable.Block = (int)_block.SelectedItem;
                if (_selected_tx && _cable.Direction == VacDirection.Output)
                {
                    MessageBox.Show(this, "Select another transmit input first.");
                    return;
                }
                if (_cable.Enabled && (_host.SelectedIndex < 0 || (_input.Enabled && _input.SelectedIndex < 0) ||
                    (_output.Enabled && _output.SelectedIndex < 0)))
                {
                    _tabs.SelectedIndex = 0;
                    MessageBox.Show(this, "Select the driver and device for each enabled direction.");
                    return;
                }
            }
            for (int j = 0; j < _cable.Paths.Length; j++)
            {
                DataGridViewCellCollection cells = _paths.Rows[j].Cells;
                if (!(cells[1].Value is VacGate) || !(cells[4].Value is VacChannels) ||
                    !Int32.TryParse(Convert.ToString(cells[2].Value), out int gain) || gain < -70 || gain > 40 ||
                    !Int32.TryParse(Convert.ToString(cells[3].Value), out int pan) || pan < -100 || pan > 100)
                {
                    MessageBox.Show(this, "Check gain (-70 to 40) and pan (-100 to 100) for " + VacRouter.Sources[j] + ".");
                    return;
                }
                _cable.Paths[j] = new VacPath { When = (VacGate)cells[1].Value, Gain = gain, Pan = pan,
                    Channels = (VacChannels)cells[4].Value };
            }
            if (!_cable.Valid(_id))
            {
                MessageBox.Show(this, "Check the name, gain (-70 to 40 dB), latency (-1 to 1000 ms) and clock settings. Minimum windows must not exceed maximums.");
                return;
            }
            if (_id >= 2 && !_cable.CheckClocks(false)) // MW0LGE(ai)
            {
                _tabs.SelectedIndex = _tabs.TabCount - 1;
                MessageBox.Show(this, "For this rate and buffer size, set the feed-forward minimum and maximum to at least " +
                    _cable.MinimumWindow() + " for each active direction.");
                return;
            }
            DialogResult = DialogResult.OK;
        }
    }
}
