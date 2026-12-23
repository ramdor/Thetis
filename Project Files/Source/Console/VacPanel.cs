// MW0LGE(ai) Keep the original VAC tabs and shortcuts. New routing is opt-in.
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Thetis
{
    internal sealed class VacPanel : UserControl
    {
        private readonly Setup _setup;
        private readonly DataGridView _grid = grid();
        private readonly ComboBox _tx = combo(215);
        private readonly Button _enable, _remove, _add, _copy, _reset;
        private readonly Label _hint = new Label { Dock = DockStyle.Bottom, Height = 23, AutoEllipsis = true };
        private readonly Timer _timer = new Timer { Interval = 500 };

        // MW0LGE(ai) The order matches VacRouter.Sources and the saved audio paths.
        internal static readonly string[] SourceTips =
        {
            "Main RX1 audio after receiver processing. During TX you only hear it if RX1 stays active.",
            "The second signal within RX1's bandwidth. Turn on MultiRX to hear it. It follows RX1 during TX.",
            "Audio from the separate RX2 receiver. RX2 must be on and able to keep receiving during TX.",
            "Your signal after transmit processing, even with speaker MON off.\nIn CW this can include the software sidetone. Adding CW Sidetone as well can double its level.",
            "The radio or ASIO mic before Thetis applies mic gain or selects another input.\nIt can carry live speech during receive.",
            "The selected mic, VAC, recording or TCI audio before transmit processing.\nIt can be live during receive. Avoid feeding it back into the same input.",
            "The combined audio sent to the speakers. It follows speaker volume, mute and MON.\nAdding the same receivers separately can double their level.",
            "The tone Thetis makes when you key in CW, even during receive.\nEnable software sidetone. A tone made by the radio is not included."
        };

        internal VacPanel(Setup setup)
        {
            _setup = setup;
            Dock = DockStyle.Fill;
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 35, WrapContents = false };
            _add = button("Add", () => edit(false, true));
            _copy = button("Duplicate", () => edit(true, true));
            _remove = button("Remove", remove);
            _enable = button("Enable", toggle);
            _reset = button("Reset to defaults", resetRouting);
            buttons.Controls.AddRange(new Control[] { _add, button("Edit", () => edit(false, false)),
                _copy, _remove, _enable, button("Statistics", statistics), _reset });
            var bottom = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 32, WrapContents = false };
            bottom.Controls.Add(new Label { AutoSize = true, Text = "Transmit input", Margin = new Padding(4, 7, 4, 0) });
            bottom.Controls.Add(_tx);
            bottom.Controls.Add(new Label { AutoSize = true, Text = "TX audio from TCI takes priority.", Margin = new Padding(6, 7, 0, 0) });
            _grid.ReadOnly = true;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.MultiSelect = false;
            _grid.Columns.Add("cable", "Cable");
            _grid.Columns.Add("status", "Status");
            _grid.Columns[0].Width = 128;
            _grid.Columns[1].Width = 83;
            string[] titles = { "RX1", "Sub", "RX2", "MON", "Mic", "TX in", "Spkr", "CW", "IQ" };
            for (int i = 0; i < titles.Length; i++)
            {
                int index = _grid.Columns.Add("source" + i, titles[i]);
                var col = _grid.Columns[index];
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                col.MinimumWidth = 42;
                col.ToolTipText = i == 8 ? "Complex receiver samples only" : VacRouter.Sources[i] + "\n" + SourceTips[i];
            }
            foreach (DataGridViewColumn col in _grid.Columns) col.SortMode = DataGridViewColumnSortMode.NotSortable;
            Controls.Add(_grid);
            Controls.Add(buttons);
            Controls.Add(bottom);
            Controls.Add(_hint);
            _grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) edit(false, false); };
            _grid.CurrentCellChanged += (s, e) => updateButtons(); // MW0LGE(ai) SelectionChanged still reports the previous cable.
            _tx.SelectionChangeCommitted += (s, e) =>
            {
                if (!canChange()) { reload(); return; }
                var next = VacRouter.Copy(VacRouter.Layout);
                next.TX = ((Choice)_tx.SelectedItem).Id;
                VacRouter.Apply(next);
            };
            _timer.Tick += (s, e) => updateButtons();
            VisibleChanged += (s, e) => { _timer.Enabled = Visible; if (Visible) reload(); };
            VacRouter.Changed += reload;
            reload();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                VacRouter.Changed -= reload;
                _timer.Dispose();
            }
            base.Dispose(disposing);
        }

        private sealed class Choice
        {
            internal int Id;
            internal string Text;
            public override string ToString() { return Text; }
        }

        internal static DataGridView grid()
        {
            return new DataGridView { Dock = DockStyle.Fill, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false, RowHeadersVisible = false, BackgroundColor = SystemColors.Window,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize };
        }

        internal static Button button(string text, Action click)
        {
            var b = new Button { Text = text, AutoSize = true, Height = 25, UseVisualStyleBackColor = true };
            b.Click += (s, e) => click();
            return b;
        }

        internal static ComboBox combo(int width)
        {
            return new ComboBox { Width = width, DropDownStyle = ComboBoxStyle.DropDownList };
        }

        private int selected()
        {
            return _grid.CurrentRow?.Tag is int id ? id : 0;
        }

        private void reload()
        {
            if (IsDisposed || Disposing) return;
            if (InvokeRequired) { if (IsHandleCreated) BeginInvoke((Action)reload); return; }
            int selected_id = selected();
            _grid.Rows.Clear();
            _tx.Items.Clear();
            _tx.Items.Add(new Choice { Id = -1, Text = "Automatic (existing split rules)" });
            _tx.Items.Add(new Choice { Id = -2, Text = "Microphone / ASIO" });
            var layout = VacRouter.Layout;
            for (int i = 0; i < VacRouter.Count; i++)
            {
                var cable = layout.Cables[i];
                if (cable == null) continue;
                string name = (i + 1) + "   " + cable.Name;
                if (cable.Direction != VacDirection.Output) _tx.Items.Add(new Choice { Id = i, Text = name });
                var row = _grid.Rows[_grid.Rows.Add(name, VacRouter.Status(i))];
                row.Tag = i;
                row.Cells[0].ToolTipText = i < 2 ? "Device settings are on the VAC" + (i + 1) + " tab." : cable.Host + "  " + cable.Output;
                bool iq = i == 0 ? Audio.VACOutputIQ : i == 1 ? Audio.VAC2OutputIQ : cable.Format != VacFormat.Audio;
                if (cable.Direction == VacDirection.Input) row.Cells[2].Value = "Input";
                else if (iq) row.Cells[10].Value = i == 1 || cable.Format == VacFormat.RX2_IQ ? "RX2" : "RX1";
                else if (!cable.Matrix)
                {
                    row.Cells[i == 0 ? 2 : 4].Value = "Auto";
                    if (i == 0) { row.Cells[3].Value = "Auto"; row.Cells[5].Value = "Auto"; }
                }
                else for (int j = 0; j < cable.Paths.Length; j++)
                {
                    var p = cable.Paths[j];
                    if (p.When == VacGate.Off) continue;
                    var cell = row.Cells[j + 2];
                    cell.Value = p.When.ToString();
                    cell.Style.BackColor = Color.FromArgb(33, 103, 116);
                    cell.Style.ForeColor = Color.White;
                    cell.ToolTipText = cell.OwningColumn.ToolTipText + "\n" + p.Gain + " dB, pan " + p.Pan + ", " + p.Channels;
                }
                if (i == selected_id) _grid.CurrentCell = row.Cells[0];
            }
            _tx.SelectedItem = _tx.Items.Cast<Choice>().First(x => x.Id == layout.TX);
            updateButtons();
        }

        private void updateButtons()
        {
            int id = selected();
            _enable.Text = VacRouter.Enabled(id) ? "Disable" : "Enable";
            _remove.Enabled = id >= 2 && id != VacRouter.Layout.TX;
            _reset.Enabled = id < 2 && _grid.CurrentRow != null;
            _copy.Enabled = _add.Enabled = Array.IndexOf(VacRouter.Layout.Cables, null) >= 0;
            foreach (DataGridViewRow row in _grid.Rows)
                if (row.Tag is int index) row.Cells[1].Value = VacRouter.Status(index);
            int tx = VacRouter.Layout.TX;
            _hint.Text = tx >= 0 && VacRouter.Status(tx) != "Running" ?
                "Selected TX input is unavailable. VAC transmit audio will be silent." :
                "Double-click a cable to edit. Auto follows the original VAC settings. RX and TX show when a source is heard.";
        }

        private bool canChange()
        {
            if (!VacRouter.Transmitting(Audio.console)) return true; // MW0LGE(ai)
            MessageBox.Show(this, "Return to receive before changing VAC routing.", "VAC routing");
            return false;
        }

        private void toggle()
        {
            if (!canChange()) return;
            int id = selected();
            if (id == 0) _setup.VACEnable = !_setup.VACEnable;
            else if (id == 1) _setup.VAC2Enable = !_setup.VAC2Enable;
            else VacRouter.Enable(id, !VacRouter.Enabled(id));
            reload();
        }

        // MW0LGE(ai) Reset only the selected original cable's routing, including inactive source settings.
        private void resetRouting()
        {
            if (!(_grid.CurrentRow?.Tag is int id) || id >= 2 || !canChange()) return;
            var original = VacRouter.Layout;
            if (MessageBox.Show(this, "Restore automatic routing for VAC" + (id + 1) +
                " and clear its custom source settings?", "VAC routing", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            if (VacRouter.Layout != original || !canChange()) return;
            var next = VacRouter.Copy(original);
            var defaults = VacCable.Create(id);
            next.Cables[id].Matrix = defaults.Matrix;
            next.Cables[id].Paths = defaults.Paths;
            VacRouter.Apply(next);
        }

        private void remove()
        {
            int id = selected();
            if (id < 2 || id == VacRouter.Layout.TX || !canChange()) return;
            var next = VacRouter.Copy(VacRouter.Layout);
            var original = VacRouter.Layout;
            if (MessageBox.Show(this, "Remove " + next.Cables[id].Name + "?", "VAC routing",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            if (VacRouter.Layout != original || !canChange()) return;
            next.Cables[id] = null;
            VacRouter.Apply(next);
        }

        private void edit(bool duplicate, bool add)
        {
            int source = selected(), id = add ? Array.IndexOf(VacRouter.Layout.Cables, null) : source;
            if (id < 0) return;
            var original = VacRouter.Layout;
            // MW0LGE(ai) Copy the active routing and the original device controls.
            var cable = duplicate ? original.Cables[source].Duplicate(source, id, _setup.TXAF) :
                add ? VacCable.Create(id) : VacRouter.Copy(original.Cables[source]);
            if (duplicate && source < 2) _setup.CopyVacDevice(source, cable);
            using (var editor = new VacEditor(id, cable, id == original.TX))
            {
                if (editor.ShowDialog(this) != DialogResult.OK || !canChange()) return;
                if (VacRouter.Layout != original)
                {
                    MessageBox.Show(this, "The VAC settings changed while editing. Please open the cable again.");
                    return;
                }
                var next = VacRouter.Copy(original);
                next.Cables[id] = cable;
                VacRouter.Apply(next);
                foreach (DataGridViewRow row in _grid.Rows)
                    if ((int)row.Tag == id) _grid.CurrentCell = row.Cells[0];
            }
        }

        private void statistics()
        {
            int id = selected();
            using (var form = new Form { Text = "VAC" + (id + 1) + " statistics", StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(660, 328), MinimizeBox = false, MaximizeBox = false, ShowInTaskbar = false })
            using (var timer = new Timer { Interval = 500 })
            {
                var table = grid();
                table.ReadOnly = true;
                // MW0LGE(ai) Only output sources have a queue before the WDSP clock matcher.
                foreach (string title in new[] { "Source", "Underflows", "Overflows", "Queue drops", "Ratio", "Fill", "Capacity" })
                    table.Columns.Add(title, title);
                table.Columns["Overflows"].ToolTipText = "On audio sources this counts WDSP buffer overflows only.";
                table.Columns["Queue drops"].ToolTipText = "Audio blocks lost before WDSP because the output queue was full. Paired sources share this count.";
                table.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                table.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                table.Columns[0].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                table.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                Action<bool> update = reset =>
                {
                    table.Rows.Clear();
                    // MW0LGE(ai) PortAudio reports device glitches independently of clock matching.
                    lock (VacRouter.Sync)
                    {
                        int active = VacRouter.VacDriverStats(id, out int missed, out int dropped, reset ? 1 : 0);
                        if (active >= 0) table.Rows.Add(active == 1 ? "Driver" : "Stopped", missed, dropped);
                    }
                    // MW0LGE(ai) Show missed routing reads and writes separately from device faults.
                    if (VacRouter.VacRouteStatsGroup(id, -2, out int reads, out int writes, out _, out _, out _, out _, out _, reset ? 1 : 0) != 0)
                        table.Rows.Add("Routing", reads, writes);
                    for (int j = -1; j < VacRouter.Sources.Length; ++j)
                    {
                        // MW0LGE(ai) ChannelMaster skips the second read or reset when both sources share a queue.
                        if (VacRouter.VacRouteStatsGroup(id, j, out int under, out int over, out double ratio,
                            out int ring, out int fill, out int drops, out int partner, reset ? 1 : 0) == 0) continue;
                        string source = j < 0 ? "Input" : VacRouter.Sources[j];
                        if (partner >= 0) source += Environment.NewLine + "+ " + VacRouter.Sources[partner];
                        table.Rows.Add(source, under, over, j < 0 ? (int?)null : drops, ratio.ToString("F7"), fill, ring);
                    }
                };
                var label = new Label { Text = "Sources shown together share counters. VAC1 and VAC2 also have diagnostics on their own tabs.",
                    Dock = DockStyle.Top, Height = 25 };
                var reset_button = button("Reset counters", () => update(true));
                reset_button.Dock = DockStyle.Bottom;
                form.Controls.Add(table);
                form.Controls.Add(label);
                form.Controls.Add(reset_button);
                timer.Tick += (s, e) => update(false);
                update(false);
                timer.Start();
                form.ShowDialog(this);
            }
        }
    }

    // MW0LGE(ai) Edit a detached copy. No live routing changes until OK.
    internal sealed class VacEditor : Form
    {
        private readonly VacCable _cable;
        private readonly int _id;
        private readonly bool _selected_tx;
        private readonly TextBox _name = new TextBox { MaxLength = 48, Width = 200 };
        private readonly CheckBox _matrix = new CheckBox { Text = "Use custom routing", AutoSize = true };
        private readonly CheckBox _enabled = new CheckBox { Text = "Enable", AutoSize = true };
        private readonly ComboBox _direction = VacPanel.combo(110), _format = VacPanel.combo(120);
        private readonly ComboBox _host = VacPanel.combo(410), _input = VacPanel.combo(410), _output = VacPanel.combo(410);
        private readonly ComboBox _rate = VacPanel.combo(110), _block = VacPanel.combo(110);
        private readonly DataGridView _paths = VacPanel.grid();
        private readonly PictureBox _flow = new PictureBox { Dock = DockStyle.Fill, BackColor = SystemColors.Window, AccessibleName = "VAC signal flow" };
        private readonly TabControl _tabs = new TabControl { Dock = DockStyle.Fill };
        private readonly PropertyGrid _advanced = new PropertyGrid { Dock = DockStyle.Fill, ToolbarVisible = false };

        internal VacEditor(int id, VacCable cable, bool selected_tx)
        {
            _id = id;
            _cable = cable;
            _selected_tx = selected_tx;
            Text = "VAC" + (id + 1) + " routing";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            ShowInTaskbar = MaximizeBox = MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(670, 428);
            var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 36 };
            top.Controls.Add(new Label { Text = "Name", AutoSize = true, Margin = new Padding(6, 7, 2, 0) });
            _name.Text = cable.Name;
            top.Controls.Add(_name);
            _matrix.Checked = cable.Matrix;
            _enabled.Checked = cable.Enabled;
            top.Controls.Add(id < 2 ? (Control)_matrix : _enabled);
            var footer = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 37, FlowDirection = FlowDirection.RightToLeft };
            var cancel = VacPanel.button("Cancel", () => DialogResult = DialogResult.Cancel);
            var ok = VacPanel.button("OK", save);
            footer.Controls.Add(cancel);
            footer.Controls.Add(ok);
            CancelButton = cancel;
            Controls.Add(_tabs);
            Controls.Add(top);
            Controls.Add(footer);

            if (id >= 2)
            {
                var devices = new TabPage("Devices");
                _tabs.TabPages.Add(devices);
                add(devices, "Direction", _direction, 14);
                add(devices, "Driver", _host, 49);
                add(devices, "From device (TX)", _input, 84);
                add(devices, "To device", _output, 119);
                add(devices, "Output format", _format, 154);
                add(devices, "Sample rate (Hz)", _rate, 189);
                add(devices, "Buffer (frames)", _block, 224);
                devices.Controls.Add(new Label { Left = 16, Top = 265, Width = 545, Height = 60,
                    Text = "Output sends audio to a device. Input supplies the transmitter when selected. Duplex does both. IQ uses both channels and cannot be mixed with audio." });
                _direction.DataSource = Enum.GetValues(typeof(VacDirection));
                _direction.SelectedItem = cable.Direction;
                _format.DataSource = Enum.GetValues(typeof(VacFormat));
                _format.SelectedItem = cable.Format;
                _rate.Items.AddRange(VacRouter.Rates.Cast<object>().ToArray());
                _block.Items.AddRange(VacRouter.Blocks.Cast<object>().ToArray());
                _rate.SelectedItem = cable.Rate;
                _block.SelectedItem = cable.Block;
                _host.Items.AddRange(Audio.GetPAHosts().ToArray());
                choose(_host, cable.Host);
                devicesForHost();
                _host.SelectionChangeCommitted += (s, e) => devicesForHost();
                _direction.SelectedIndexChanged += (s, e) => updateMode();
                _format.SelectedIndexChanged += (s, e) => updateMode();
            }
            var routing = new TabPage("Sources");
            _tabs.TabPages.Add(routing);
            _paths.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Source", ReadOnly = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells, ToolTipText = "Audio to send out of this cable. Hover over a source for details." });
            // MW0LGE(ai) Keep dropdown edits as enum values when the grid commits the displayed text.
            _paths.Columns.Add(new DataGridViewComboBoxColumn { HeaderText = "Active during", FillWeight = 105,
                ToolTipText = "RX means receiving, TX means transmitting. Both allows either. This does not turn on a source or select the transmit input.",
                ValueType = typeof(VacGate), DataSource = Enum.GetValues(typeof(VacGate)) });
            _paths.Columns.Add("gain", "Gain (dB)");
            _paths.Columns.Add("pan", "Pan");
            _paths.Columns[2].FillWeight = 75;
            _paths.Columns[2].ToolTipText = "Adjust this source from -70 to +40 dB. Zero leaves its level unchanged.";
            _paths.Columns[3].FillWeight = 50;
            _paths.Columns[3].ToolTipText = "Set -100 for left, 0 for centre or +100 for right. Choose Mono first to keep both channels on one side.";
            _paths.Columns.Add(new DataGridViewComboBoxColumn { HeaderText = "Channels", FillWeight = 85,
                ToolTipText = "Stereo keeps both channels. Mono mixes them. Left or Right copies one channel to both sides. Swap reverses them.",
                ValueType = typeof(VacChannels), DataSource = Enum.GetValues(typeof(VacChannels)) });
            _paths.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Availability", ReadOnly = true, FillWeight = 210,
                ToolTipText = "What the radio settings allow when powered on, even if this route is off. This is not an audio level meter." });
            foreach (DataGridViewColumn col in _paths.Columns) col.SortMode = DataGridViewColumnSortMode.NotSortable;
            _paths.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _paths.EditMode = DataGridViewEditMode.EditOnEnter;
            for (int j = 0; j < cable.Paths.Length; j++)
            {
                var path = cable.Paths[j];
                int row = _paths.Rows.Add(VacRouter.Sources[j], path.When, path.Gain.ToString(), path.Pan.ToString(), path.Channels);
                var cells = _paths.Rows[row].Cells;
                cells[0].ToolTipText = cells[5].ToolTipText = VacPanel.SourceTips[j];
            }
            // MW0LGE(ai) Keep a saved RX or Both selection valid, including copies of automatic VAC1.
            var monitor = (DataGridViewComboBoxCell)_paths.Rows[3].Cells[1];
            var saved = (VacGate)monitor.Value;
            monitor.DataSource = saved == VacGate.RX || saved == VacGate.Both
                ? new[] { VacGate.Off, VacGate.TX, saved } : new[] { VacGate.Off, VacGate.TX };
            monitor.ToolTipText = "Use TX for processed audio. Older RX and Both routes can also carry the software CW sidetone during receive.";

            // MW0LGE(ai) Preview the grid as edited. Neither tab writes to the running mixer.
            var flow = new TabPage("Signal flow");
            _tabs.TabPages.Add(flow);
            flow.Controls.Add(_flow);
            _flow.Paint += drawFlow;
            _tabs.Deselecting += (s, e) => { if (e.TabPage == routing && !_paths.EndEdit()) e.Cancel = true; };
            var timer = new Timer { Interval = 500 };
            // MW0LGE(ai) Keep the existing status checks, but only repaint a changed diagram.
            (bool, bool, bool, bool, bool, bool, bool, string) last_flow = default;
            void refresh(bool entering = false)
            {
                timer.Enabled = routing.Visible || flow.Visible;
                if (timer.Enabled) updateAvailability();
                if (!flow.Visible) return;
                var state = (Audio.console?.PowerOn == true, Audio.MOX, Audio.RX2Enabled, Audio.VFOBTX, Audio.MON,
                    id < 2 && VacRouter.Enabled(id), id == 0 ? Audio.VACOutputIQ : id == 1 && Audio.VAC2OutputIQ, flowInput());
                if (entering || state != last_flow) _flow.Invalidate();
                last_flow = state;
            }
            timer.Tick += (s, e) => refresh();
            routing.VisibleChanged += (s, e) => refresh();
            flow.VisibleChanged += (s, e) => refresh(true);
            _name.TextChanged += (s, e) => _flow.Invalidate();
            _enabled.CheckedChanged += (s, e) => _flow.Invalidate();
            Disposed += (s, e) => timer.Dispose();
            routing.Controls.Add(_paths);
            routing.Controls.Add(new Label { Dock = DockStyle.Bottom, Height = 76,
                Text = (id < 2 ? "Use the original VAC tab for devices, latency, levels and IQ. IQ overrides this matrix.\r\n" : "") +
                    "RX means receiving and TX means transmitting. Availability shows what your radio settings allow when powered on. Hover over a source or heading for help.\r\nMic and TX Input can carry live speech during receive. Avoid routing back into the TX input." });
            if (id >= 2)
            {
                var advanced = new TabPage("Levels, latency and clocks");
                _tabs.TabPages.Add(advanced);
                _advanced.SelectedObject = cable;
                advanced.Controls.Add(_advanced);
            }
            _matrix.CheckedChanged += (s, e) => { updateMode(); _flow.Invalidate(); };
            Shown += (s, e) => updateMode();
        }

        // MW0LGE(ai) Report source availability without changing the user's routing or polling the audio stream.
        private void updateAvailability()
        {
            var console = Audio.console;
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
            var tone_unavailable = tone_issue == null ? VacGate.Off : VacGate.Both;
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
            var cell = _paths.Rows[row].Cells[5];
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
            var g = e.Graphics;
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
            using (var bold = new Font(Font, FontStyle.Bold))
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
                    using (var pen = new Pen(colour, 2))
                    using (var brush = new SolidBrush(colour))
                    {
                        // MW0LGE(ai) Static chevrons point away from the source and down towards the cable.
                        void arrows(int x, int y, bool down)
                        {
                            int size = Math.Max(3, pad / 5);
                            Point point(int along, int across) => down ? new Point(x + across, y + along) : new Point(x + sign * along, y + across);
                            var smoothing = g.SmoothingMode;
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
                                var cells = _paths.Rows[i].Cells;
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
                var output = new Rectangle(mid - w / 3, output_y - step, 2 * (w / 3), 2 * step);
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

        private static void add(Control page, string title, Control control, int y)
        {
            page.Controls.Add(new Label { Text = title, Left = 16, Top = y + 4, Width = 130 });
            control.Location = new Point(155, y);
            page.Controls.Add(control);
        }

        private static void choose(ComboBox box, string current)
        {
            if (current.Length > 0 && !box.Items.Contains(current)) box.Items.Add(current);
            box.SelectedItem = current;
        }

        private void devicesForHost()
        {
            _input.Items.Clear();
            _output.Items.Clear();
            int index = Audio.GetPAHosts().IndexOf(_host.Text);
            if (index >= 0)
            {
                int count = PA19.PA_GetHostApiInfo(index).deviceCount;
                for (int i = 0; i < count; ++i)
                {
                    int dev = PA19.PA_HostApiDeviceIndexToDeviceIndex(index, i);
                    if (dev < 0) continue;
                    var info = PA19.PA_GetDeviceInfo(dev);
                    if (info.maxInputChannels > 0) _input.Items.Add(info.name);
                    if (info.maxOutputChannels >= 2) _output.Items.Add(info.name);
                }
            }
            if (_host.Text != _cable.Host) return;
            choose(_input, _cable.Input);
            choose(_output, _cable.Output);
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
                var cells = _paths.Rows[j].Cells;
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
