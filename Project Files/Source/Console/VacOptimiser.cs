// MW0LGE(ai) VAC presets, temporary receive-only trials and diagnostics. No work on the audio threads.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Thetis
{
    public partial class Setup
    {
        private void addVacOptimiser(Control group, int id)
        {
            var button = VacPanel.button("Presets and optimisation...", () => OptimiseVac(id));
            button.Location = new Point(10, btnVAC1AdvancedDefault.Top + 8);
            group.Controls.Add(button);
            toolTip1.SetToolTip(button, "Choose a clock preset or test the clock and latency separately for this cable.");
        }

        internal void OptimiseVac(int id)
        {
            if (id < 0 || id >= VacRouter.Count || VacRouter.Layout.Cables[id] == null || VacOptimiser.Active) return;
            using (var dialog = new VacOptimiser(this, id)) dialog.ShowDialog(this);
        }

        // MW0LGE(ai) These legacy options are not part of the routing JSON.
        internal string VacIdentity(int id)
        {
            if (id >= 2) return _current_profile;
            return _current_profile + "|" + (id == 0 ? chkAudio2Stereo : chkAudioStereo3).Checked +
                "|" + (id == 0 ? chkVAC1OldVarIn : chkVAC2OldVarIn).Checked +
                "|" + (id == 0 ? chkVAC1OldVarOut : chkVAC2OldVarOut).Checked;
        }

        // Use the original controls and their update handlers only when the user accepts a preset.
        internal void ApplyVacClock(int id, bool input, VacClock clock)
        {
            bool first = id == 0;
            var gain = first ? (input ? udVAC1FeedbackGainIn : udVAC1FeedbackGainOut) : (input ? udVAC2FeedbackGainIn : udVAC2FeedbackGainOut);
            var prop_min = first ? (input ? udVAC1PropMinIn : udVAC1PropMinOut) : (input ? udVAC2PropMinIn : udVAC2PropMinOut);
            var prop_max = first ? (input ? udVAC1PropMaxIn : udVAC1PropMaxOut) : (input ? udVAC2PropMaxIn : udVAC2PropMaxOut);
            var ff_min = first ? (input ? udVAC1FFMinIn : udVAC1FFMinOut) : (input ? udVAC2FFMinIn : udVAC2FFMinOut);
            var ff_max = first ? (input ? udVAC1FFMaxIn : udVAC1FFMaxOut) : (input ? udVAC2FFMaxIn : udVAC2FFMaxOut);
            var alpha = first ? (input ? udVAC1FFAlphaIn : udVAC1FFAlphaOut) : (input ? udVAC2FFAlphaIn : udVAC2FFAlphaOut);
            gain.Value = (decimal)clock.Gain;
            prop_max.Value = (int)clock.PropMax;
            prop_min.Value = clock.PropMin;
            ff_max.Value = (int)clock.FFMax;
            ff_min.Value = clock.FFMin;
            alpha.Value = (decimal)clock.Alpha;
        }

        // MW0LGE(ai) The accepted stream is already open. Mirror only its selected setting, without reopening it.
        internal void ApplyVacLatency(int id, bool input, bool driver, int ms)
        {
            bool first = id == 0;
            var manual = first
                ? (driver ? (input ? chkAudioLatencyPAInManual : chkAudioLatencyPAOutManual) : (input ? chkAudioLatencyManual2 : chkAudioLatencyManual2_Out))
                : (driver ? (input ? chkVAC2LatencyPAInManual : chkVAC2LatencyPAOutManual) : (input ? chkVAC2LatencyManual : chkVAC2LatencyOutManual));
            var value = first
                ? (driver ? (input ? udAudioLatencyPAIn : udAudioLatencyPAOut) : (input ? udAudioLatency2 : udAudioLatency2_Out))
                : (driver ? (input ? udVAC2LatencyPAIn : udVAC2LatencyPAOut) : (input ? udVAC2Latency : udVAC2LatencyOut));
            bool previous = initializing;
            try
            {
                initializing = true;
                value.Value = ms;
                manual.Checked = value.Enabled = true;
                if (first)
                {
                    if (driver && input) { Audio.LatencyPAIn = ms; Audio.VAC1LatencyPAInManual = true; }
                    else if (driver) { Audio.LatencyPAOut = ms; Audio.VAC1LatencyPAOutManual = true; }
                    else if (input) { Audio.Latency2 = ms; Audio.VAC1LatencyManual = true; }
                    else { Audio.Latency2_Out = ms; Audio.VAC1LatencyManualOut = true; }
                }
                else
                {
                    if (driver && input) { Audio.VAC2LatencyPAIn = ms; Audio.VAC2LatencyPAInManual = true; }
                    else if (driver) { Audio.VAC2LatencyPAOut = ms; Audio.VAC2LatencyPAOutManual = true; }
                    else if (input) { Audio.Latency3 = ms; Audio.VAC2LatencyManual = true; }
                    else { Audio.VAC2LatencyOut = ms; Audio.VAC2LatencyOutManual = true; }
                }
            }
            finally { initializing = previous; }
        }
    }

    // MW0LGE(ai) Use the existing diagnostics. Count each shared matcher once, even for paired sources.
    internal sealed class VacReading
    {
        internal int Driver, Routing, Under, Over, Drops, Late, Mask;
        internal double Load, Delay, Ring, CapacityMs, Pressure;
        // MW0LGE(ai) Keep each queue with its own ring. A duplex restart can affect either side.
        internal double Buffered, OppositeBuffered, OppositeDelay, Period;
        internal double Events = double.MaxValue;
        internal bool Complete = true;
        internal int Opposite, OppositeMask;
        internal readonly uint[] Reads = new uint[VacRouter.Sources.Length + 3], Writes = new uint[VacRouter.Sources.Length + 3];
        internal readonly double[] Ratios = new double[VacRouter.Sources.Length + 3];

        internal void Add(int source, int under, int over, int drops, double ratio, int capacity, int fill, double ring_ms)
        {
            if (source == -2) { Routing = under + over; return; }
            if (capacity <= 0) return;
            Mask |= 1 << (source + 3);
            Under += under;
            Over += over;
            Drops += drops;
            Ratios[source + 3] = ratio;
            Ring = Math.Max(Ring, ring_ms);
            if (fill > 0) CapacityMs = Math.Max(CapacityMs, ring_ms * capacity / fill);
            Pressure = Math.Max(Pressure, Math.Abs(2.0 * fill / capacity - 1));
        }

        internal void Buffer(bool selected, int source, double ring_ms, double queue_ms)
        {
            if (source >= 0 && queue_ms < 0) Complete = false;
            double ms = ring_ms + Math.Max(0, queue_ms);
            if (selected) Buffered = Math.Max(Buffered, ms);
            else OppositeBuffered = Math.Max(OppositeBuffered, ms);
        }

        internal void CheckProgress(VacReading previous)
        {
            for (int i = 0; i < Reads.Length; ++i)
                if (((Mask | OppositeMask) & (1 << i)) != 0 &&
                    (Reads[i] == previous.Reads[i] || Writes[i] == previous.Writes[i]))
                    throw new InvalidOperationException("Audio stopped moving through a buffer. Check the device and active sources.");
        }

        internal static VacReading Read(int id, bool input)
        {
            var reading = new VacReading();
            var ms = new double[3];
            lock (VacRouter.Sync)
            {
                if (VacRouter.VacDriverStats(id, out int under, out int over, 0) != 1 ||
                    VacRouter.VacStreamTiming(id, out double from, out double to, out reading.Load, out _, out reading.Late, 0) == 0)
                    throw new InvalidOperationException("The audio device stopped responding.");
                reading.Driver = under + over;
                reading.Delay = input ? from : to;
                reading.OppositeDelay = input ? to : from;
                for (int j = -3; j < VacRouter.Sources.Length; ++j)
                {
                    if (VacRouter.VacRouteTiming(id, j, out under, out over, out double ratio, out int capacity,
                        out int fill, out int drops, out _, 0, ms) == 0) continue;
                    bool selected = input == (j == -1);
                    if (selected || j == -2) reading.Add(j, under, over, drops, ratio, capacity, fill, ms[0]);
                    else
                    {
                        reading.Opposite += under + over + drops;
                        reading.OppositeMask |= 1 << (j + 3);
                    }
                    if (j == -2) continue;
                    if (capacity <= 0 || VacRouter.VacRouteProgress(id, j, out reading.Reads[j + 3],
                        out reading.Writes[j + 3], out double events, out double period) == 0)
                        throw new InvalidOperationException("The audio path changed during the test.");
                    reading.Events = Math.Min(reading.Events, events);
                    reading.Period = Math.Max(reading.Period, period);
                    reading.Buffer(selected, j, ms[0], ms[1]);
                }
            }
            if (reading.Mask == 0) throw new InvalidOperationException("No active buffer for this direction. Check the sources and try again.");
            return reading;
        }

        internal string Advice(VacReading previous)
        {
            if (previous == null || previous.Mask != Mask) return "Watching this cable for new problems...";
            if (Driver > previous.Driver) return "The driver reported a gap or lost audio. Try a larger PortAudio latency or device block size.";
            if (Late > previous.Late || Load >= 90) return "Audio processing is short of time. Reduce CPU load or try a larger device block size.";
            if (Drops > previous.Drops) return "Queued audio was lost. Check for long driver gaps or CPU spikes before changing the clock.";
            if (Routing > previous.Routing) return "A route missed audio. Check that the source is running and the device is still connected.";
            if (Under > previous.Under || Over > previous.Over) return "A ring buffer ran low or filled up. Try clock optimisation first, then a little more ring latency if needed.";
            if (Pressure > 0.94 && previous.Pressure > 0.94) return "Buffer fill is near a limit. If errors start rising, test the clock settings for that direction.";
            if (Mask == 0) return "No individual buffers to assess. Check the active sources or the original VAC tabs.";
            return "No new errors detected. Keep the current settings if the audio sounds clean.";
        }
    }

    // MW0LGE(ai) Compare deltas, never clear the operator's counters to run a test.
    internal sealed class VacTrial
    {
        internal readonly VacCable Cable;
        internal readonly string Name;
        private readonly VacReading _first;
        private VacReading _last;
        private readonly double[] _low, _high;
        private int _samples;
        private double _ring, _pressure, _buffered, _opposite;
        private int _complete;
        internal int Startup { get; set; }
        internal double Total => _complete == 0 || Driver < 0 ? -1 : Driver + _buffered / _complete;
        private double opposite => _last.OppositeDelay + _opposite / Math.Max(1, _complete);
        internal double Swing { get; private set; }
        internal double MinFillMargin { get; private set; } = 1;
        internal int Under => _last.Under - _first.Under;
        internal int Over => _last.Over - _first.Over;
        internal int Other => _last.Driver - _first.Driver + _last.Routing - _first.Routing + _last.Late - _first.Late + _last.Drops - _first.Drops + _last.Opposite - _first.Opposite;
        internal int Errors => Startup + Under + Over + Other;
        internal double Ring => _ring / Math.Max(1, _samples);
        internal double Driver => _last.Delay;
        internal double HalfRing => _last.CapacityMs / 2;
        // Prefer steady clocks and room on both sides of the buffer. A 100 ppm swing costs one percentage point.
        internal double Score => _pressure / Math.Max(1, _samples) + Swing * 100;
        internal int Samples => _samples;
        internal VacReading Last => _last;
        internal double MeanLoad { get; private set; }

        internal VacTrial(VacCable cable, string name, VacReading first)
        {
            Cable = cable;
            Name = name;
            _last = _first = first;
            _low = (double[])first.Ratios.Clone();
            _high = (double[])first.Ratios.Clone();
        }

        internal void Add(VacReading next)
        {
            if (next.Mask != _last.Mask || next.OppositeMask != _last.OppositeMask || next.Opposite < _last.Opposite ||
                next.Driver < _last.Driver || next.Routing < _last.Routing ||
                next.Under < _last.Under || next.Over < _last.Over || next.Late < _last.Late || next.Drops < _last.Drops)
                throw new InvalidOperationException("The stream or its counters changed during the test.");
            for (int i = 0; i < next.Ratios.Length; ++i)
            {
                _low[i] = Math.Min(_low[i], next.Ratios[i]);
                _high[i] = Math.Max(_high[i], next.Ratios[i]);
                Swing = Math.Max(Swing, _high[i] - _low[i]);
            }
            MinFillMargin = Math.Min(MinFillMargin, 1 - next.Pressure);
            _pressure += next.Pressure;
            _ring += next.Ring;
            if (next.Complete)
            {
                ++_complete;
                _buffered += next.Buffered;
                _opposite += next.OppositeBuffered;
            }
            _last = next;
            ++_samples;
            MeanLoad += (next.Load - MeanLoad) / _samples;
        }

        internal bool Better(VacTrial best, bool clock, bool driver)
        {
            if (Errors != 0 || _samples == 0 || MeanLoad >= 90 || _last.Mask != best._last.Mask ||
                _last.OppositeMask != best._last.OppositeMask) return false;
            if (clock) return best.Other == 0 && (best.Errors != 0 || Score + 0.01 < best.Score * 0.90);

            // MW0LGE(ai) A faster request must also reduce measured end-to-end buffering.
            if (MinFillMargin < 0.05 || Total < 0 || best.Total < 0 || Total + 0.1 >= best.Total ||
                _complete * 2 < _samples || best._complete * 2 < best._samples) return false;
            if (_last.OppositeMask != 0 && (_last.OppositeDelay < 0 || best._last.OppositeDelay < 0 ||
                opposite > best.opposite + 0.1)) return false;
            return driver ? Driver + 0.05 < best.Driver : HalfRing < best.HalfRing && Ring + 0.1 < best.Ring;
        }
    }

    internal sealed class VacOptimiser : Form
    {
        internal static readonly object TxSync = new object(); // MW0LGE(ai) Serialise CAT and TCI requests with test boundaries.
        private static volatile bool _active;
        internal static bool Active => _active;
        private static readonly string[] _names = { "Current / custom", "Default", "Low latency", "Balanced", "Stable" };
        private readonly Setup _setup;
        private readonly int _id;
        private readonly VacLayout _layout;
        private readonly VacCable _original;
        private readonly string _identity;
        private readonly int _profile;
        private int _generation, _duration;
        private VacReading _initial, _progress_reading;
        private double _progress_time;
        private int _opening_errors;
        private readonly ComboBox _direction = VacPanel.combo(180), _mode = VacPanel.combo(180), _preset = VacPanel.combo(180);
        private readonly CheckBox _extended = new CheckBox { Text = "Long test (5 min or more)", AutoSize = true };
        private readonly Label _hint = new Label { Dock = DockStyle.Fill }, _status = new Label { Dock = DockStyle.Fill };
        private readonly DataGridView _comparison = VacPanel.grid(), _results = VacPanel.grid();
        private readonly ToolTip _help = new ToolTip { AutoPopDelay = 15000 }; // MW0LGE(ai)
        private readonly ProgressBar _progress = new ProgressBar { Dock = DockStyle.Fill };
        private readonly Button _start, _apply, _close;
        private readonly Timer _timer = new Timer { Interval = 250 };
        private readonly Stopwatch _watch = new Stopwatch();
        private readonly Queue<KeyValuePair<string, VacCable>> _pending = new Queue<KeyValuePair<string, VacCable>>();
        private VacCable _proposed, _current;
        private VacTrial _baseline, _best, _trial;
        private string _stage;
        private bool _temporary, _testing, _confirming;
        private bool input => (VacDirection)_direction.SelectedItem == VacDirection.Input;
        private bool clock => _mode.SelectedIndex == 0;
        private bool driver => _mode.SelectedIndex == 2;
        // MW0LGE(ai) Use the same measurement window for every setting, including the confirmation.
        internal static int LongSeconds(VacClock selected, VacClock other, double events, bool presets)
        {
            int window(VacClock value) => Math.Max((int)value.FFMax, (int)value.PropMax);
            int size = Math.Max(window(selected), presets ? 262144 : 0);
            if (other != null) size = Math.Max(size, window(other));
            return Math.Max(300, 3 + (int)Math.Ceiling(size / events));
        }

        private static void setActive(bool active)
        {
            var radio = Audio.console;
            lock (TxSync)
            {
                if (active && (Active || radio == null || !radio.CanOptimiseVac))
                    throw new InvalidOperationException("Release PTT and return to receive first.");
                if (!active) radio?.RequireVacPttRelease();
                _active = active;
            }
            // MW0LGE(ai) Publish both edges of receive_only, including cancel and driver failure.
            try { radio?.AudioProcessingChangedHandlers?.Invoke(); }
            catch (Exception ex) { Debug.WriteLine(ex); }
        }

        internal VacOptimiser(Setup setup, int id)
        {
            _setup = setup;
            _id = id;
            _layout = VacRouter.Layout;
            _original = snapshot();
            _identity = setup.VacIdentity(id);
            _profile = VacRouter.ProfileGeneration;
            _generation = VacRouter.StreamGeneration(id);
            Text = "VAC" + (id + 1) + " presets and optimisation";
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            MinimizeBox = false;
            ClientSize = new Size(730, 555);
            MinimumSize = Size;
            var page = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, Padding = new Padding(9) };
            void add(Control control, int height)
            {
                page.RowStyles.Add(height == 0 ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.Absolute, height));
                page.Controls.Add(control, 0, page.RowStyles.Count - 1);
            }
            var choices = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2 };
            void choice(int column, string title, ComboBox box, string tip)
            {
                choices.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 1));
                var label = new Label { Text = title, AutoSize = true };
                choices.Controls.Add(label, column, 0);
                _help.SetToolTip(label, tip);
                _help.SetToolTip(box, tip);
                box.Dock = DockStyle.Fill;
                choices.Controls.Add(box, column, 1);
            }
            choice(0, "Direction", _direction, "Input brings audio into Thetis. Output sends it to your device.");
            choice(1, "Optimise", _mode, "Clock matching keeps the buffer steady. Latency tests try to reduce the delay in Thetis or the driver.");
            choice(2, "Clock preset", _preset, "Preview a set of clock settings without changing latency. Choose Apply to keep it.");
            if (_original.Direction != VacDirection.Input) _direction.Items.Add(VacDirection.Output);
            if (_original.Direction != VacDirection.Output) _direction.Items.Add(VacDirection.Input);
            _direction.Format += (s, e) => e.Value = (VacDirection)e.ListItem == VacDirection.Input ? "Input (from VAC)" : "Output (to VAC)";
            _direction.FormattingEnabled = true;
            _mode.Items.AddRange(new[] { "Clock matching", "Latency - ring buffer", "Latency - PortAudio" });
            _preset.Items.AddRange(_names);
            _direction.SelectedIndex = _mode.SelectedIndex = _preset.SelectedIndex = 0;
            add(choices, 48);
            add(_hint, 40);
            void columns(DataGridView grid, params string[] names)
            {
                grid.ReadOnly = true;
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                foreach (string name in names)
                {
                    int index = grid.Columns.Add(name, name);
                    grid.Columns[index].SortMode = DataGridViewColumnSortMode.NotSortable;
                }
                grid.Columns[0].FillWeight = 150;
            }
            columns(_comparison, "Setting", "Current", "Proposed");
            _comparison.Columns["Setting"].ToolTipText = "Hover over a setting to see what it does.";
            _comparison.Columns["Current"].ToolTipText = "Your original settings before the test.";
            _comparison.Columns["Proposed"].ToolTipText = "The preset, test or recommendation being shown. Only Apply saves a change.";
            columns(_results, "Test", "Start", "Under", "Over", "Other", "Ring ms", "Driver ms", "Total ms", "Swing ppm");
            _results.Columns["Start"].ToolTipText = "Errors before measuring, including the first 10 seconds. A setting with errors cannot win.";
            _results.Columns["Under"].ToolTipText = "Ring buffer underflows while measuring.";
            _results.Columns["Over"].ToolTipText = "Ring buffer overflows while measuring.";
            _results.Columns["Other"].ToolTipText = "Driver errors, late calls, missed routes, queue drops and errors in the opposite direction.";
            _results.Columns["Total ms"].ToolTipText = "Driver delay plus the average of the longest ring and queue path in this direction.";
            _results.Columns["Swing ppm"].ToolTipText = "Range of the estimated clock correction in parts per million. Smaller means steadier.";
            _results.Columns["Ring ms"].ToolTipText = "Average time in the fullest audio buffer for this direction, excluding driver and routing queues.";
            _results.Columns["Driver ms"].ToolTipText = "Delay reported by the driver. It can differ from the number you requested.";
            _results.Columns["Test"].ToolTipText = "Clock preset or requested delay. The Check row repeats the best result before recommending it.";
            add(_comparison, 190);
            add(_results, 0);
            add(_progress, 20);
            add(_status, 47);
            _start = VacPanel.button("Auto optimise", () => { if (_temporary && !_testing) finish("Original settings restored."); else start(); });
            _apply = VacPanel.button("Apply", apply);
            _close = VacPanel.button("Close", () => { if (_testing) finish("Test cancelled."); else Close(); });
            // MW0LGE(ai) Explain the test and the recovery actions separately.
            _help.SetToolTip(_extended, "Test each setting for at least five minutes. Large clock windows can take longer.");
            _help.SetToolTip(_progress, "Progress for the setting being tested. The bar restarts for each setting.");
            _help.SetToolTip(_apply, "Keep the proposed settings for this direction. The other direction keeps its settings.");
            const string start_tip = "Compare settings on this cable while receiving. The test temporarily blocks transmission and can interrupt audio.";
            const string close_tip = "Close without applying the proposal.";
            _start.TextChanged += (s, e) => _help.SetToolTip(_start, _temporary && !_testing
                ? "Try to reopen the original device after reconnecting it." : start_tip);
            _help.SetToolTip(_start, start_tip);
            _close.TextChanged += (s, e) => _help.SetToolTip(_close, _testing ? "Stop testing and restore the original settings."
                : _temporary ? "Stop this cable and close. Your saved settings stay unchanged." : close_tip);
            _help.SetToolTip(_close, close_tip);
            CancelButton = _close;
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            buttons.Controls.AddRange(new Control[] { _close, _apply, _start, _extended });
            add(buttons, 36);
            Controls.Add(page);
            foreach (var box in new[] { _direction, _mode, _preset }) box.SelectionChangeCommitted += (s, e) => select();
            _timer.Tick += (s, e) => tick();
            FormClosing += (s, e) =>
            {
                if (_testing)
                {
                    finish("Test cancelled.");
                    e.Cancel = _temporary && e.CloseReason == CloseReason.UserClosing;
                }
                else if (_temporary) stopFailedPreview();
            };
            select();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_testing) finish("Test cancelled.");
                if (_temporary) stopFailedPreview();
                _timer.Dispose();
                _help.Dispose();
            }
            base.Dispose(disposing);
        }

        private VacCable snapshot()
        {
            var cable = VacRouter.Copy(_layout.Cables[_id]);
            if (_id < 2) _setup.CopyVacDevice(_id, cable);
            return cable;
        }

        private bool sameCable => _layout == VacRouter.Layout && _profile == VacRouter.ProfileGeneration &&
            _identity == _setup.VacIdentity(_id) && _generation == VacRouter.StreamGeneration(_id);

        private void check(bool running)
        {
            var radio = Audio.console;
            if (radio == null || !radio.CanOptimiseVac || _setup.TestIMD)
                throw new InvalidOperationException("Return to receive and switch off tune, two-tone and QSK first.");
            if (!sameCable || (_id < 2 && Newtonsoft.Json.JsonConvert.SerializeObject(snapshot()) !=
                Newtonsoft.Json.JsonConvert.SerializeObject(_original)))
                throw new InvalidOperationException("The VAC settings changed. Close this window and open it again.");
            if (running && (VacRouter.Status(_id) != "Running" || !VacRouter.HasVacProgress()))
                throw new InvalidOperationException("Start this cable with the current ChannelMaster before testing.");
        }

        // MW0LGE(ai) The defaults match WDSP. All presets leave forced ratios, Old VAR and latencies alone.
        internal static VacCable Preset(VacCable original, bool input, int index)
        {
            var next = VacRouter.Copy(original);
            var current = input ? next.InClock : next.OutClock;
            if (index == 0 || current.Ratio != 0) return next;
            var value = new VacClock { Slew = current.Slew }; // MW0LGE(ai) Never shorten a live recovery ramp.
            switch (index)
            {
                case 2:
                    value.PropMin = 2048;
                    value.PropMax = VacWindow.N8192;
                    value.FFMax = VacWindow.N131072;
                    break;
                case 3:
                    value.PropMin = 2048;
                    value.FFMax = VacWindow.N131072;
                    break;
                case 4:
                    value.PropMax = VacWindow.N32768;
                    value.Alpha = 0.005;
                    break;
            }
            value.CheckWindow(next.MinimumWindow(), true);
            if (input) next.InClock = value;
            else next.OutClock = value;
            return next;
        }

        private VacClock settings(VacCable cable) => input ? cable.InClock : cable.OutClock;
        private int latency(VacCable cable) => driver ? (input ? cable.PAIn : cable.PAOut) : (input ? cable.InLatency : cable.OutLatency);

        internal static VacCable WithLatency(VacCable original, bool input, bool driver, int ms)
        {
            var next = VacRouter.Copy(original);
            if (driver && input) next.PAIn = ms;
            else if (driver) next.PAOut = ms;
            else if (input) next.InLatency = ms;
            else next.OutLatency = ms;
            return next;
        }

        private void select()
        {
            _results.Rows.Clear();
            _progress.Value = 0;
            bool fixed_ratio = clock && settings(_original).Ratio != 0;
            _preset.Enabled = clock && !fixed_ratio;
            _hint.Text = fixed_ratio ? "This direction has a forced ratio. Clear Force in the cable settings before changing the clock."
                : !clock ? "Tests only the selected latency. Clock matching stays unchanged. Driver requests may be rounded or ignored."
                : _preset.SelectedIndex == 0 ? "Keep your manual settings, choose a preset or compare all presets automatically. Latency stays unchanged."
                : new[] { "", "Default clock matching. Keeps your slew time.", "Faster response to changes in buffer fill.", "Quicker initial response with more averaging.", "More smoothing for clocks that vary slowly." }[_preset.SelectedIndex] + " Latency stays unchanged.";
            _start.Enabled = !fixed_ratio && VacRouter.Status(_id) == "Running" && VacRouter.HasVacProgress();
            _status.Text = _start.Enabled ? "Receive only. Quick screening takes 10 + 30 seconds per setting. Long tests cover the full clock window.\nThis cable can pause briefly. Original settings return before you choose Apply."
                : fixed_ratio ? "Latency tests remain available with a forced clock." : "Auto tests require an active cable and the matching ChannelMaster build.";
            showProposal(clock ? Preset(_original, input, _preset.SelectedIndex) : _original);
        }

        private void showProposal(VacCable proposed)
        {
            _proposed = proposed;
            _comparison.Rows.Clear();
            // MW0LGE(ai) Use the same help on the name and both values in each row.
            void setting(string name, object current, object proposed_value, string tip)
            {
                int index = _comparison.Rows.Add(name, current, proposed_value);
                foreach (DataGridViewCell cell in _comparison.Rows[index].Cells) cell.ToolTipText = tip;
            }
            if (clock)
            {
                var a = settings(_original);
                var b = settings(proposed);
                setting("Feedback gain", a.Gain.ToString("0.########"), b.Gain.ToString("0.########"), VacClock.GainHelp);
                setting("Slew (ms)", a.Slew, b.Slew, VacClock.SlewHelp);
                setting("Proportional minimum", a.PropMin, b.PropMin, VacClock.PropMinHelp);
                setting("Proportional maximum", (int)a.PropMax, (int)b.PropMax, VacClock.PropMaxHelp);
                setting("Feed-forward minimum", a.FFMin, b.FFMin, VacClock.FFMinHelp);
                setting("Feed-forward maximum", (int)a.FFMax, (int)b.FFMax, VacClock.FFMaxHelp);
                setting("Feed-forward alpha", a.Alpha, b.Alpha, VacClock.AlphaHelp);
                _apply.Enabled = !a.Values().SequenceEqual(b.Values());
            }
            else
            {
                string ms(int value) => value < 0 ? "Device default" : value + " ms";
                setting("Ring buffer", ms(input ? _original.InLatency : _original.OutLatency), ms(input ? proposed.InLatency : proposed.OutLatency), VacCable.RingHelp);
                setting("PortAudio request", ms(input ? _original.PAIn : _original.PAOut), ms(input ? proposed.PAIn : proposed.PAOut), VacCable.DriverHelp);
                _apply.Enabled = latency(proposed) != latency(_original);
            }
            _comparison.ClearSelection();
        }

        private void start()
        {
            if (_testing || Active) return;
            try
            {
                check(true);
                if (clock && settings(_original).Ratio != 0) return;
                setActive(true);
                _testing = true;
                _direction.Enabled = _mode.Enabled = _preset.Enabled = _start.Enabled = _extended.Enabled = _apply.Enabled = false;
                _close.Text = "Cancel test";
                _results.Rows.Clear();
                _pending.Clear();
                _baseline = _best = null;
                _confirming = false;
                _current = _original;
                _pending.Enqueue(new KeyValuePair<string, VacCable>("Current", _original));
                nextTrial();
                _timer.Start();
            }
            catch (Exception ex) { finish(ex.Message); }
        }

        // MW0LGE(ai) Use a bounded set of requests based on the measured buffer and driver sizes.
        internal static int[] Requests(int current, double measured, int limit)
        {
            int basis = Math.Min(limit, Math.Max(1, (int)Math.Ceiling(current < 0 ? measured : current)));
            var choices = new List<int> { basis * 3 / 4, basis / 2, basis / 4, 0 };
            return choices.Select(x => Math.Min(limit, x)).Where(x => x != current).Distinct().ToArray();
        }

        private void plan()
        {
            if (clock)
            {
                for (int i = 1; i < _names.Length; ++i)
                {
                    var next = Preset(_original, input, i);
                    if (!settings(_original).Values().SequenceEqual(settings(next).Values()))
                        _pending.Enqueue(new KeyValuePair<string, VacCable>(_names[i], next));
                }
            }
            else
            {
                double measured = driver ? _baseline.Driver : _baseline.HalfRing;
                if (measured < 0) throw new InvalidOperationException("The device did not report a latency for this direction.");
                foreach (int ms in Requests(latency(_original), measured, _id < 2 ? 240 : 1000))
                    _pending.Enqueue(new KeyValuePair<string, VacCable>(ms + " ms", WithLatency(_original, input, driver, ms)));
            }
        }

        private void preview(VacCable cable, bool restart)
        {
            try { VacRouter.Preview(_id, cable, restart); }
            finally { _generation = VacRouter.StreamGeneration(_id); }
        }

        private void verifyDevice()
        {
            if (VacRouter.Status(_id) != "Running" || VacRouter.VacDriverStats(_id, out _, out _, 0) != 1)
                throw new InvalidOperationException("The audio device did not start or stopped responding.");
        }

        private void nextTrial()
        {
            check(true);
            var entry = _pending.Dequeue();
            _stage = entry.Key;
            var previous = _trial?.Last;
            _trial = null;
            lock (VacRouter.Sync)
            {
                if (!sameCable) throw new InvalidOperationException("The VAC settings changed.");
                bool restart = driver || (!clock && _id < 2);
                bool replaced = _id < 2 || entry.Value != _current;
                if (entry.Value != _original)
                {
                    _temporary = true;
                    if (clock && _id < 2) previewLegacyClock(settings(_current), settings(entry.Value));
                    else preview(entry.Value, restart);
                    _current = entry.Value;
                }
                _initial = _progress_reading = VacReading.Read(_id, input);
                _progress_time = 0;
                // Reopened streams have fresh counters. In-place changes keep the other direction and driver.
                _opening_errors = 0;
                if (_baseline == null)
                {
                    var other = _initial.OppositeMask == 0 ? null : (input ? _original.OutClock : _original.InClock);
                    _duration = _extended.Checked ? LongSeconds(settings(_original), other, _initial.Events, clock) : 30;
                }
                else
                {
                    // MW0LGE(ai) Count faults during the change itself, without charging a new
                    // trial for counters retained from the preceding one.
                    _opening_errors = _initial.Driver + _initial.Late + _initial.Routing + _initial.Opposite +
                        _initial.Under + _initial.Over + _initial.Drops;
                    if (!restart)
                    {
                        _opening_errors -= previous.Driver + previous.Late + previous.Routing + previous.Opposite;
                        if (!replaced) _opening_errors -= previous.Under + previous.Over;
                        if (!replaced || _id < 2) _opening_errors -= previous.Drops;
                        if (_opening_errors < 0) throw new InvalidOperationException("The VAC counters changed during the test.");
                    }
                }
            }
            showProposal(entry.Value);
            _apply.Enabled = false;
            _progress.Value = 0;
            _watch.Restart();
        }

        // A legacy trial bypasses the controls and profile storage. Keep the other direction running.
        private void previewLegacyClock(VacClock before, VacClock after)
        {
            int type = input ? 1 : 0;
            void window(int old_max, int min, int max, Action<int, int, int> set_min, Action<int, int, int> set_max)
            {
                if (max > old_max) set_max(_id, type, max);
                set_min(_id, type, min);
                if (max < old_max) set_max(_id, type, max);
            }
            lock (VacRouter.Sync)
            {
                ivac.SetIVACFeedbackGain(_id, type, after.Gain);
                window((int)before.PropMax, after.PropMin, (int)after.PropMax, ivac.SetIVACPropRingMin, ivac.SetIVACPropRingMax);
                window((int)before.FFMax, after.FFMin, (int)after.FFMax, ivac.SetIVACFFRingMin, ivac.SetIVACFFRingMax);
                ivac.SetIVACFFAlpha(_id, type, after.Alpha);
            }
        }

        private void tick()
        {
            if (!_testing) return;
            try
            {
                const int settle = 10;
                var radio = Audio.console;
                if (radio == null || !radio.CanOptimiseVac || _setup.TestIMD || !sameCable || VacRouter.Status(_id) != "Running")
                    throw new InvalidOperationException("The radio or cable changed. Test stopped.");
                double elapsed = _watch.Elapsed.TotalSeconds;
                int total = settle + _duration;
                _progress.Value = Math.Min(100, (int)(100 * elapsed / total));
                _status.Text = "Receive only   |   " + _stage + "   |   " + (elapsed < settle ? "Settling" : "Measuring") +
                    "   |   " + Math.Max(0, total - (int)elapsed) + " s left for this setting.\nCancel at any time to restore the original settings.";
                var reading = VacReading.Read(_id, input);
                if (elapsed - _progress_time >= Math.Max(3, 4 * reading.Period))
                {
                    reading.CheckProgress(_progress_reading);
                    _progress_reading = reading;
                    _progress_time = elapsed;
                }
                if (_trial == null)
                {
                    if (elapsed < settle) return;
                    var startup = new VacTrial(_current, _stage, _initial);
                    startup.Add(reading);
                    _trial = new VacTrial(_current, _stage, reading) { Startup = _opening_errors + startup.Errors };
                }
                else _trial.Add(reading);
                if (elapsed < total) return;
                if (_trial.Samples < _duration * 2) throw new InvalidOperationException("Too few readings. Please repeat with less load on the PC.");
                check(true);
                _results.Rows.Add(_stage, _trial.Startup, _trial.Under, _trial.Over, _trial.Other, _trial.Ring.ToString("F2"),
                    _trial.Driver < 0 ? "-" : _trial.Driver.ToString("F2"), _trial.Total < 0 ? "-" : _trial.Total.ToString("F2"),
                    (_trial.Swing * 1000000).ToString("F1"));
                foreach (DataGridViewCell cell in _results.Rows[_results.Rows.Count - 1].Cells)
                    cell.ToolTipText = cell.OwningColumn.ToolTipText;
                _results.FirstDisplayedScrollingRowIndex = _results.Rows.Count - 1;
                if (_baseline == null)
                {
                    _baseline = _best = _trial;
                    plan();
                }
                else if (_confirming)
                {
                    if (!_trial.Better(_baseline, clock, driver))
                    {
                        finish("The improvement did not hold on the second test. Keep the current settings.");
                        return;
                    }
                }
                else if (_trial.Better(_baseline, clock, driver) && _trial.Better(_best, clock, driver)) _best = _trial;
                if (_pending.Count == 0 && !_confirming && _best != _baseline)
                {
                    _confirming = true;
                    _pending.Enqueue(new KeyValuePair<string, VacCable>("Check " + _best.Name, _best.Cable));
                }
                if (_pending.Count > 0) nextTrial();
                else finish(_best == _baseline ? "No clear improvement measured. Keep the current settings."
                    : "Recommended " + _best.Name + ". Check the results and choose Apply to keep this change.", true);
            }
            catch (Exception ex) { finish(ex.Message); }
        }

        // MW0LGE(ai) Only touch a stream we still own. Restore from the live controls/layout
        // if the operator loaded another profile without actually replacing this stream.
        private void restore()
        {
            if (!_temporary) return;
            lock (VacRouter.Sync)
            {
                string status = VacRouter.Status(_id);
                if (status != "Off" && status != "Standby" && _generation == VacRouter.StreamGeneration(_id))
                {
                    if (_id < 2 && clock && status == "Running" && _testing)
                        previewLegacyClock(settings(_current), settings(snapshot()));
                    else
                        preview(null, _id < 2 || driver || status != "Running" || !_testing);
                    verifyDevice();
                }
                _temporary = false;
            }
        }

        private void stopFailedPreview()
        {
            try
            {
                lock (VacRouter.Sync)
                    if (_generation == VacRouter.StreamGeneration(_id)) VacRouter.StopPreview(_id);
            }
            finally
            {
                _temporary = false;
                setActive(false);
            }
        }

        private void finish(string message, bool complete = false)
        {
            if (!_testing && !_temporary) { _status.Text = message; return; }
            _timer.Stop();
            _watch.Stop();
            try { restore(); }
            catch (Exception ex)
            {
                // Keep the test transmit interlock until recovery or an explicit stop.
                _testing = false;
                _direction.Enabled = _mode.Enabled = _preset.Enabled = _extended.Enabled = _apply.Enabled = false;
                _start.Enabled = true;
                _start.Text = "Retry restore";
                _close.Text = "Stop VAC and close";
                _status.Text = "Restore failed. " + ex.Message + "\nReceive only. Reconnect and retry, or close to stop this VAC. Saved settings are unchanged.";
                return;
            }
            _testing = false;
            setActive(false);
            _start.Text = "Auto optimise";
            _close.Text = "Close";
            _direction.Enabled = _mode.Enabled = _extended.Enabled = true;
            _preset.Enabled = clock;
            _start.Enabled = sameCable && VacRouter.Status(_id) == "Running" && VacRouter.HasVacProgress();
            _preset.SelectedIndex = complete && clock && _best != _baseline ? Array.IndexOf(_names, _best.Name) : 0;
            showProposal(complete ? _best.Cable : _original);
            _progress.Value = complete ? 100 : 0;
            _status.Text = message + "\nYour saved settings have not changed.";
            if (complete && _best != _baseline)
            {
                _results.ClearSelection();
                foreach (DataGridViewRow row in _results.Rows)
                    if (Equals(row.Cells[0].Value, _best.Name)) row.Selected = true;
            }
        }

        private void apply()
        {
            if (Active || !_apply.Enabled) return;
            bool acquired = false;
            try
            {
                check(!clock);
                setActive(true);
                acquired = true;
                lock (VacRouter.Sync)
                {
                    check(!clock);
                    if (_id < 2 && clock)
                    {
                        try { _setup.ApplyVacClock(_id, input, settings(_proposed)); }
                        catch
                        {
                            _setup.ApplyVacClock(_id, input, settings(_original));
                            throw;
                        }
                    }
                    else
                    {
                        if (VacRouter.Status(_id) == "Running")
                        {
                            _temporary = true;
                            preview(_proposed, driver || _id < 2);
                            verifyDevice();
                            check(!clock);
                        }
                        if (_id >= 2) VacRouter.AcceptPreview(_id, _proposed);
                        else _setup.ApplyVacLatency(_id, input, driver, latency(_proposed));
                        _temporary = false;
                    }
                }
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                if (_temporary)
                {
                    acquired = false;
                    finish(ex.Message);
                }
                else _status.Text = ex.Message;
            }
            finally { if (acquired) setActive(false); }
        }
    }
}
