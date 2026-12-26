/*  ConsoleSliders.cs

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

// MW0LGE(ai) Console slider bindings. The original console still owns the values and all radio actions.
using System;
using System.Windows.Forms;

namespace Thetis
{
    public partial class Console
    {
        internal sealed class SliderOption
        {
            internal readonly string Id, Button, Name, Caption, Units;
            internal readonly Func<Console, PrettyTrackBar> Main, Second;

            internal SliderOption(string id, string button, string name, string caption, string units, Func<Console, PrettyTrackBar> main,
                Func<Console, PrettyTrackBar> second = null)
            {
                Id = id;
                Button = button;
                Name = name;
                Caption = caption;
                Units = units;
                Main = main;
                Second = second;
            }

            public override string ToString() => Name;
        }

        // MW0LGE(ai) Stable IDs are independent of the displayed text and list order.
        internal static readonly SliderOption[] SliderOptions =
        {
            new SliderOption("master_af", null, "Master AF", "Master AF", "", c => c.ptbAF),
            new SliderOption("rx_af", null, "Receiver AF", "AF", "", c => c.ptbRX1AF, c => c.ptbRX2AF),
            new SliderOption("gain", null, "Receiver gain", "Gain", "", c => c.ptbRX0Gain, c => c.ptbRX2Gain),
            new SliderOption("sub_gain", null, "RX1 Sub gain", "Sub gain", "", c => c.ptbRX1Gain),
            new SliderOption("pan", "SubRX", "Receiver pan", "Pan", "", c => c.ptbPanMainRX, c => c.ptbRX2Pan),
            new SliderOption("sub_pan", "Swap", "RX1 Sub pan", "Sub pan", "", c => c.ptbPanSubRX),
            new SliderOption("agc", null, "AGC gain", "AGC", " dB", c => c.ptbRF, c => c.ptbRX2RF),
            new SliderOption("sql", "SQL", "Squelch", "SQL", " dBm", c => c.ptbSquelch, c => c.ptbRX2Squelch),
            new SliderOption("drive", null, "Drive", "Drive", "", c => c.ptbPWR),
            new SliderOption("tune", null, "Tune power", "Tune", "", c => c.ptbTune),
            new SliderOption("mic", "MIC", "Mic gain", "Mic", " dB", c => c.ptbMic),
            new SliderOption("fm_mic", null, "FM mic gain", "FM mic", " dB", c => c.ptbFMMic),
            new SliderOption("comp", "COMP", "Compressor", "COMP", " dB", c => c.ptbCPDR),
            new SliderOption("vox", "VOX", "VOX threshold", "VOX", " dB", c => c.ptbVOX),
            // The hidden ptbNoiseGate has no DSP handler. Setup uses one live VOX/DEXP threshold.
            new SliderOption("dexp", "DEXP", "DEXP threshold", "DEXP", " dB", c => c.ptbVOX),
            new SliderOption("vac_rx", null, "VAC RX gain", "VAC RX", " dB", c => c.ptbVACRXGain),
            new SliderOption("vac_tx", null, "VAC TX gain", "VAC TX", " dB", c => c.ptbVACTXGain),
            new SliderOption("width", null, "RX1 filter width", "Width", " Hz", c => c.ptbFilterWidth),
            new SliderOption("shift", "Reset", "RX1 filter shift", "Shift", "", c => c.ptbFilterShift),
            new SliderOption("zoom", "ZTB", "Display zoom", "Zoom", "×", c => c.ptbDisplayZoom),
            new SliderOption("display_pan", "Centre", "Display pan", "Pan", "%", c => c.ptbDisplayPan),
            new SliderOption("cw_speed", null, "CW speed", "CW", " wpm", c => c.ptbCWSpeed),
            new SliderOption("apf_gain", "APF", "CW APF gain", "APF gain", " dB", c => c.ptbCWAPFGain),
            new SliderOption("apf_width", null, "CW APF bandwidth", "APF BW", " Hz", c => c.ptbCWAPFBandwidth),
            new SliderOption("apf_tune", "Type", "CW APF tune", "APF tune", " Hz", c => c.ptbCWAPFFreq)
        };

        internal sealed class SliderState
        {
            internal readonly int Minimum, Maximum, Value, Limit;
            internal readonly bool Enabled, Limited, Green, Adjusting, ShowLimit, Feedback;
            internal readonly bool ButtonEnabled, ButtonOn, DexpEnabled, DexpOn;
            internal readonly System.Drawing.Color LimitColor;
            internal readonly string Number, WithUnits, LimitText, LimitUnits, Caption, ButtonText, DragText;

            internal SliderState(PrettyTrackBar bar, string number, string units, string limit, string requested, string caption,
                bool feedback, string button_text, bool button_enabled, bool button_on, bool dexp_enabled, bool dexp_on)
            {
                Minimum = bar.Minimum;
                Maximum = bar.Maximum;
                Value = bar.Value;
                Limit = bar.LimitValue;
                Limited = bar.LimitEnabled;
                LimitColor = bar.LimitBarColor;
                Adjusting = bar.AdjustingLimit;
                ShowLimit = Limited && (Adjusting || bar.ShowingLimit);
                Green = bar.GreenThumb;
                Enabled = bar.Enabled && Maximum > Minimum;
                LimitText = limit;
                LimitUnits = limit == null ? null : limit + units;
                Number = bar.IsConstrained ? "(" + number + ")" : number;
                WithUnits = bar.IsConstrained ? "(" + number + units + ")" : number + units;
                DragText = bar.IsConstrained ? requested + units + " (limit " + LimitUnits + ")" : WithUnits;
                Caption = caption;
                Feedback = feedback;
                ButtonText = button_text;
                ButtonEnabled = button_enabled;
                ButtonOn = button_on;
                DexpEnabled = dexp_enabled;
                DexpOn = dexp_on;
            }

            internal float Position(int value) => Maximum <= Minimum ? 0f : (value - Minimum) / (float)(Maximum - Minimum);
        }

        // MW0LGE(ai) The audio and render threads never have to read WinForms controls.
        private PrettyTrackBar _container_power_input;
        private volatile float _slider_vox_db = -200f;
        private event Action _slider_sql_changed, _slider_rx2_sql_changed, _slider_vox_changed;

        private bool sliderVoxMode => _rx1_dsp_mode == DSPMode.LSB || _rx1_dsp_mode == DSPMode.USB ||
            _rx1_dsp_mode == DSPMode.DSB || _rx1_dsp_mode == DSPMode.AM || _rx1_dsp_mode == DSPMode.SAM ||
            _rx1_dsp_mode == DSPMode.FM;

        private unsafe void updateSliderVoxPeak()
        {
            double peak = 0;
            cmaster.GetDEXPPeakSignal(0, &peak);
            if (mic_boost && Audio.VOXGain > 0) peak /= Audio.VOXGain;
            _slider_vox_db = peak > 0 ? (float)Math.Min(0, 20 * Math.Log10(peak)) : -200f;
            _slider_vox_changed?.Invoke();
        }

        internal sealed class SliderSource
        {
            private readonly Console _console;
            private readonly SliderOption _option;
            private readonly Control _button;
            private readonly RadioButton[] _zoom;
            internal static readonly string[] ZoomLabels = { "ZTB", "0.5x", "1x", "2x", "4x" };
            internal volatile int ZoomSelected, ZoomEnabled;
            private readonly bool _vac, _sql, _vox, _power;
            private bool _detached;
            internal readonly PrettyTrackBar Bar;
            internal readonly int RX;
            internal readonly bool Sub;
            internal volatile SliderState State;
            internal event Action Changed;
            internal bool Unused => Changed == null;

            internal SliderSource(Console console, SliderOption option, int rx)
            {
                _console = console;
                _option = option;
                RX = rx;
                Bar = (rx == 2 ? option.Second : option.Main)(console);
                Sub = Bar == console.ptbRX1Gain || Bar == console.ptbPanSubRX;
                _sql = Bar == console.ptbSquelch || Bar == console.ptbRX2Squelch;
                _vox = Bar == console.ptbVOX;
                _vac = Bar == console.ptbVACRXGain || Bar == console.ptbVACTXGain;
                _power = Bar == console.ptbPWR || Bar == console.ptbTune;
                _button = button();
                if (option.Id == "zoom")
                    _zoom = new RadioButton[] { console.radDisplayZoom05, console.radDisplayZoom1x, console.radDisplayZoom2x, console.radDisplayZoom4x };
                subscribe(true);
                refresh();
            }

            private Control button()
            {
                switch (_option.Id)
                {
                    case "pan": return RX == 1 ? _console.chkEnableMultiRX : null;
                    case "sub_pan": return _console.chkPanSwap;
                    case "sql": return RX == 2 ? _console.chkRX2Squelch : _console.chkSquelch;
                    case "mic": return _console.chkMicMute;
                    case "comp": return _console.chkCPDR;
                    case "vox": return _console.chkVOX;
                    case "shift": return _console.btnFilterShiftReset;
                    case "zoom": return _console.btnDisplayZTB;
                    case "display_pan": return _console.btnDisplayPanCenter;
                    case "apf_gain": return _console.chkCWAPFEnabled;
                    case "apf_tune": return _console.btnAPF_type;
                    default: return null;
                }
            }

            private void watch(Control control, bool attach)
            {
                if (control == null) return;
                if (attach) control.EnabledChanged += changed;
                else control.EnabledChanged -= changed;
                if (control is Button)
                {
                    if (attach) control.TextChanged += changed;
                    else control.TextChanged -= changed;
                }
                else if (control is RadioButton radio)
                {
                    if (attach) radio.CheckedChanged += changed;
                    else radio.CheckedChanged -= changed;
                }
                else if (control is CheckBox check)
                {
                    if (attach) check.CheckStateChanged += changed;
                    else check.CheckStateChanged -= changed;
                }
                else if (control is NumericUpDown number)
                {
                    if (attach) number.ValueChanged += changed;
                    else number.ValueChanged -= changed;
                }
            }

            private void subscribe(bool attach)
            {
                watch(Bar, attach);
                watch(_button, attach);
                if (_vox) watch(_console.chkNoiseGate, attach);
                if (_zoom != null)
                    foreach (RadioButton preset in _zoom) watch(preset, attach);
                if (Bar == _console.ptbFilterWidth)
                {
                    watch(_console.udFilterLow, attach);
                    watch(_console.udFilterHigh, attach);
                }
                if (attach)
                {
                    Bar.ContainerChanged += refresh;
                    _console.ModeChangeHandlers += modeChanged;
                    if (_sql && RX == 1) _console._slider_sql_changed += sample;
                    if (_sql && RX == 2) _console._slider_rx2_sql_changed += sample;
                    if (_vox) _console._slider_vox_changed += sample;
                }
                else
                {
                    Bar.ContainerChanged -= refresh;
                    _console.ModeChangeHandlers -= modeChanged;
                    if (_sql && RX == 1) _console._slider_sql_changed -= sample;
                    if (_sql && RX == 2) _console._slider_rx2_sql_changed -= sample;
                    if (_vox) _console._slider_vox_changed -= sample;
                }
            }

            internal void ContextChanged()
            {
                _sample_time = 0;
                if (_vac || _power) refresh();
                else Changed?.Invoke();
            }

            internal void Detach()
            {
                _detached = true;
                subscribe(false);
            }

            private void changed(object sender, EventArgs e)
            {
                if (_sql && sender == _button) _sample_time = 0;
                refresh();
            }
            private void modeChanged(int rx, DSPMode old_mode, DSPMode new_mode, Band old_band, Band new_band)
            {
                if (rx != (RX == 2 ? 2 : 1) && Bar != _console.ptbVACTXGain) return; // MW0LGE(ai) TX can follow RX2.
                _sample_time = 0;
                if (_sql || _vac || _vox) refresh();
                else Changed?.Invoke();
            }

            private volatile int _sample_time;
            private void sample()
            {
                if (State == null || !State.Feedback) return;
                _sample_time = Environment.TickCount;
                Changed?.Invoke();
            }

            internal float Level
            {
                get
                {
                    if ((!_sql && !_vox) || !State.Feedback || _sample_time == 0 ||
                        unchecked((uint)(Environment.TickCount - _sample_time)) > 350) return float.NaN;
                    if (_vox) return _console._slider_vox_db;
                    if (_console._mox || (RX == 2 && !_console.rx2_enabled)) return float.NaN;
                    return RX == 2 ? _console.rx2_sql_data : _console.sql_data;
                }
            }

            internal bool Transmitting => _console._mox &&
                (RX == 0 && !Sub || (RX == 2) == (_console.rx2_enabled && _console._slider_vfo_b));

            internal bool Available
            {
                get
                {
                    if (RX == 2 && !_console.rx2_enabled) return false;
                    // MW0LGE(ai) Reject input before either a trackbar or a preset is changed.
                    if (_console._tci_display_stream_in_use && (_zoom != null || Bar == _console.ptbDisplayPan)) return false;
                    if (Bar == _console.ptbVACTXGain && !_console.canAdjustVacTX(_console.vacTXTarget, _console._slider_vfo_b)) return false;
                    if (Bar == _console.ptbTune && _console._tuneDrivePowerSource != DrivePowerSource.TUNE_SLIDER &&
                        _console._2ToneDrivePowerSource != DrivePowerSource.TUNE_SLIDER) return false;
                    if (Bar == _console.ptbFilterWidth || Bar == _console.ptbFilterShift)
                    {
                        DSPMode mode = _console._rx1_dsp_mode;
                        if (mode == DSPMode.FM || mode == DSPMode.SPEC || mode == DSPMode.DRM) return false;
                    }
                    return true;
                }
            }

            // Compare the logical destination as well as the trackbar instance during capture.
            internal (Band, DSPMode, bool, bool, int, string, string, int, int, int) Context =>
                (_console._tx_band, Bar == _console.ptbVACTXGain ? _console.vacTXMode(_console._slider_vfo_b) :
                 RX == 2 ? _console._rx2_dsp_mode : _console._rx1_dsp_mode,
                 _console._mox, _console._slider_vfo_b, _console.tx_xvtr_index, _console._tx_profile,
                 _console._pa_profile_name, Bar == _console.ptbVACTXGain ? _console.vacTXTarget : _vac && _console.useSecondVacRXGain ? 1 : 0,
                 _sql ? (int)((CheckBox)_button).CheckState : 0, _console._slider_context);

            internal void Adjust(object sender, MouseEventArgs e, int value, bool limit, bool wheel)
            {
                PrettyTrackBar previous = _console._container_power_input;
                if (_power) _console._container_power_input = Bar;
                try
                {
                    if (wheel) Bar.ScrollWheel(sender, e);
                    else Bar.ContainerScroll(sender, e, value, limit);
                }
                finally
                {
                    if (_power) _console._container_power_input = previous;
                }
            }

            private Control activeButton(bool dexp)
            {
                if (dexp) return _console.chkNoiseGate;
                return _button;
            }

            // MW0LGE(ai) Resolve the actual source on hover, including DEXP and each zoom preset.
            internal Control ButtonControl(bool dexp, int part)
            {
                if (part == 0) return activeButton(dexp);
                return _zoom != null && part > 0 && part <= _zoom.Length ? _zoom[part - 1] : null;
            }

            internal void Press(bool dexp, int part, MouseEventArgs e)
            {
                Control control = activeButton(dexp);
                if (control == null || !control.Enabled) return;
                if (_zoom != null && part > 0)
                {
                    RadioButton preset = _zoom[part - 1];
                    if (e.Button == MouseButtons.Left && preset.Enabled) preset.Checked = true;
                    return;
                }
                if (e.Button == MouseButtons.Right)
                {
                    if (_console.IsSetupFormNull) return;
                    if (_sql) _console.chkSquelch_MouseDown(control, e);
                    else if (_vox) _console.chkVOX_MouseDown(control, e);
                    else if (control == _console.chkCPDR) _console.chkCPDR_MouseDown(control, e);
                    else if (control == _console.chkMicMute) _console.chkMicMute_MouseDown(control, e);
                    else if (control == _console.btnAPF_type) _console.btnAPF_type_MouseDown(control, e);
                    else if (control == _console.chkCWAPFEnabled) _console.chkCWAPFEnabled_MouseDown(control, e);
                    else if (control == _console.btnDisplayZTB) _console.btnDisplayZTB_MouseUp(control, e);
                    return;
                }
                if (control is CheckBox check)
                {
                    if (check.ThreeState) check.CheckState = (CheckState)(((int)check.CheckState + 1) % 3);
                    else check.Checked = !check.Checked;
                }
                else if (control == _console.btnAPF_type) _console.btnAPF_type_Click(control, e);
                else if (control == _console.btnDisplayZTB) _console.btnDisplayZTB_Click(control, e);
                else if (control == _console.btnDisplayPanCenter) _console.btnDisplayPanCenter_Click(control, e);
                else if (control == _console.btnFilterShiftReset) _console.btnFilterShiftReset_Click(control, e);
            }

            private void refresh()
            {
                if (_detached || Bar.IsDisposed) return;
                if (Bar.InvokeRequired)
                {
                    Bar.BeginInvoke(new Action(refresh));
                    return;
                }
                int value = Bar.Value;
                string number = value.ToString();
                string units = _option.Units;
                string caption = (RX == 0 ? "" : "RX" + RX + " ") + _option.Caption;
                string button_text = _option.Button;
                bool feedback = _vox && _console.sliderVoxMode;
                string limit = null;
                string requested = number;
                Control control = activeButton(false);
                CheckBox check = control as CheckBox;
                if (_power)
                {
                    if (Bar == _console.ptbTune)
                    {
                        bool tune = _console._tuneDrivePowerSource == DrivePowerSource.TUNE_SLIDER;
                        bool tone = _console._2ToneDrivePowerSource == DrivePowerSource.TUNE_SLIDER;
                        caption = tune && tone ? "Tu | 2T" : tone ? "2Tone" : "Tune";
                    }
                    int setting = Bar.ConstrainedValue;
                    int ceiling = Bar.LimitValue;
                    if (!_console.IsSetupFormNull && _console.SetupForm.GetPABandUsesMaxPower(_console.TXBand) && Bar.Maximum > Bar.Minimum)
                    {
                        float watts = _console.SetupForm.GetPABandMaxPower(_console.TXBand);
                        if (Bar.IsConstrained) requested = ((int)(value / (float)(Bar.Maximum - Bar.Minimum) * watts)).ToString();
                        setting = (int)(setting / (float)(Bar.Maximum - Bar.Minimum) * watts);
                        ceiling = (int)(ceiling / (float)(Bar.Maximum - Bar.Minimum) * watts);
                        units = " W";
                    }
                    number = setting.ToString();
                    limit = ceiling.ToString();
                }
                else if (_vac)
                {
                    // MW0LGE(ai) Custom cables have their own gain control in VAC routing.
                    if (Bar == _console.ptbVACRXGain) caption = _console.useSecondVacRXGain ? "VAC2 RX" : "VAC1 RX";
                    else
                    {
                        int id = _console.vacTXTarget;
                        caption = id < 0 ? "Mic" : "VAC" + (id + 1) + " TX";
                        if (id != 0 && id != 1)
                        {
                            number = "—";
                            units = "";
                        }
                    }
                }
                else if (Bar == _console.ptbFilterWidth)
                    number = (_console.RX1FilterHigh - _console.RX1FilterLow).ToString();
                else if (Bar == _console.ptbDisplayPan)
                    number = (value / 10.0).ToString("0.#");
                else if (Bar == _console.ptbDisplayZoom)
                    number = (100.0 / Math.Max(1, Bar.Maximum + Bar.Minimum - value)).ToString("0.##");
                else if (Bar == _console.ptbCWAPFGain)
                    number = (value / 10.0).ToString("0.#");
                else if (_sql)
                {
                    bool voice = check.CheckState == CheckState.Indeterminate;
                    button_text = voice ? "VSQL" : "SQL";
                    if ((RX == 2 ? _console._rx2_dsp_mode : _console._rx1_dsp_mode) == DSPMode.FM || voice)
                    {
                        number = ((int)((value + 160) / 160f * 100f)).ToString();
                        units = "%";
                    }
                    else feedback = true;
                }
                else if (_option.Id == "apf_tune") button_text = control.Text;
                if (_zoom != null)
                {
                    int enabled = 0, selected = 0;
                    for (int i = 0; i < _zoom.Length; i++)
                    {
                        if (_zoom[i].Enabled) enabled |= 1 << i;
                        if (_zoom[i].Checked) selected = i + 1;
                    }
                    ZoomEnabled = enabled;
                    ZoomSelected = selected;
                }
                State = new SliderState(Bar, number, units, limit, requested, caption, feedback, button_text,
                    control != null && control.Enabled, check?.Checked ?? false,
                    _vox && _console.chkNoiseGate.Enabled, _vox && _console.chkNoiseGate.Checked);
                Changed?.Invoke();
            }
        }

        // MW0LGE(ai) Look up live, localised help on the UI thread, including any mode-dependent changes.
        internal bool ContainerTXActive => _mox;
        internal ToolTip ContainerTips => toolTip1;

        internal string ContainerButtonTip(MeterManager.clsButtonBox box, int index, int rx)
        {
            if (toolTip1?.Active != true || index < 0 || index >= box.Buttons) return null;
            OtherButtonId id = box is MeterManager.clsOtherButtons other ? other.HoveredButton(index) : OtherButtonId.UNKNOWN;
            Control control = containerButton(box, id, index, rx);
            string tip = control == null || control.IsDisposed ? null : toolTip1.GetToolTip(control);
            return string.IsNullOrEmpty(tip) ? OtherButtonIdHelpers.OtherButtonIDToTooltip(id) : tip;
        }

        private Control containerButton(MeterManager.clsButtonBox box, OtherButtonId id, int index, int rx)
        {
            bool second = rx == 2;
            if (box is MeterManager.clsModeButtonBox)
            {
                DSPMode mode = (DSPMode)((int)DSPMode.LSB + index);
                string suffix = mode == DSPMode.FM ? "FMN" : mode.ToString();
                return second ? panelRX2Mode?.Controls["radRX2Mode" + suffix] : panelMode?.Controls["radMode" + suffix];
            }
            if (box is MeterManager.clsBandButtonBox bands)
            {
                if (bands.ButtonBands == BandGroups.GEN && index < 14) return getButtonForBand(Band.BLMF + index);
                if (bands.ButtonBands == BandGroups.VHF && index < 14) return getButtonForBand(Band.VHF0 + index);
                if (bands.ButtonBands != BandGroups.HF) return null;
                if (index < 11) return getButtonForBand(Band.B160M + index);
                if (index == 12) return btnBandVHF;
                if (index == 13) return radBandWWV;
                return null;
            }
            switch (id)
            {
                case OtherButtonId.POWER: return chkPower;
                case OtherButtonId.MON: return chkMON;
                case OtherButtonId.TUN: return chkTUN;
                case OtherButtonId.MOX: return chkMOX;
                case OtherButtonId.TWOTON: return chk2TONE;
                case OtherButtonId.DUP: return chkRX2SR;
                case OtherButtonId.REC: return ckQuickRec;
                case OtherButtonId.PLAY: return ckQuickPlay;
                case OtherButtonId.NR: return second ? chkRX2NR : chkNR;
                case OtherButtonId.ANF: return second ? chkRX2ANF : chkANF;
                case OtherButtonId.NB: return second ? chkRX2NB : chkNB;
                case OtherButtonId.SNB: return second ? chkRX2NB2 : chkDSPNB2;
                case OtherButtonId.MNF: return chkTNF;
                case OtherButtonId.MNF_PLUS: return btnTNFAdd;
                case OtherButtonId.SPLT: return chkVFOSplit;
                case OtherButtonId.A_TO_B: return btnVFOAtoB;
                case OtherButtonId.B_TO_A: return btnVFOBtoA;
                case OtherButtonId.IF_TO_V: return btnIFtoVFO;
                case OtherButtonId.SWAP_AB: return btnVFOSwap;
                case OtherButtonId.ZERO_BEAT: return btnZeroBeat;
                case OtherButtonId.AVG: return second ? chkRX2DisplayAVG : chkDisplayAVG;
                case OtherButtonId.PEAK_HOLD: return second ? chkRX2DisplayPeak : chkDisplayPeak;
                case OtherButtonId.VAC1: return chkVAC1;
                case OtherButtonId.VAC2: return chkVAC2;
                case OtherButtonId.MUTE: return second ? chkRX2Mute : chkMUT;
                case OtherButtonId.BIN: return second ? chkRX2BIN : chkBIN;
                case OtherButtonId.SUBRX: return chkEnableMultiRX;
                case OtherButtonId.PAN_SWAP: return chkPanSwap;
                case OtherButtonId.XPA: return chkExternalPA;
                case OtherButtonId.MIC: return chkMicMute;
                case OtherButtonId.COMP: return chkCPDR;
                case OtherButtonId.VOX: return chkVOX;
                case OtherButtonId.DEXP: return chkNoiseGate;
                case OtherButtonId.RX_EQ: return chkRXEQ;
                case OtherButtonId.TX_EQ: return chkTXEQ;
                case OtherButtonId.TX_FILTER: return chkShowTXFilter;
                case OtherButtonId.RIT: return chkRIT;
                case OtherButtonId.XIT: return chkXIT;
                case OtherButtonId.RIT0: return btnRITReset;
                case OtherButtonId.XIT0: return btnXITReset;
                case OtherButtonId.SQL: return second ? chkRX2Squelch : chkSquelch;
                case OtherButtonId.PAN_CENTRE: return btnDisplayPanCenter;
                case OtherButtonId.ZTB: return btnDisplayZTB;
                case OtherButtonId.ZOOM_0P5: return radDisplayZoom05;
                case OtherButtonId.ZOOM_1: return radDisplayZoom1x;
                case OtherButtonId.ZOOM_2: return radDisplayZoom2x;
                case OtherButtonId.ZOOM_4: return radDisplayZoom4x;
                case OtherButtonId.VFO_SYNC: return chkVFOSync;
                case OtherButtonId.LOCK_A: return chkVFOLock;
                case OtherButtonId.LOCK_B: return chkVFOBLock;
                case OtherButtonId.TUNE_STEP_U: return btnTuneStepChangeLarger;
                case OtherButtonId.TUNE_STEP_D: return btnTuneStepChangeSmaller;
                default: return null;
            }
        }

        // MW0LGE(ai) Invalidate an old gesture even if streaming starts and stops between moves.
        private void refreshDisplaySliders()
        {
            _slider_context++;
            ptbDisplayZoom.RefreshContainer(false);
            ptbDisplayPan.RefreshContainer(false);
        }

        private SliderSource[,] _container_sliders;
        private volatile bool _slider_vfo_b;
        private int _slider_context;
        private int _slider_bindings;

        private void sliderContextChanged(object sender, EventArgs e)
        {
            if (ptbAF.InvokeRequired)
            {
                ptbAF.BeginInvoke(new EventHandler(sliderContextChanged), sender, e);
                return;
            }
            _slider_vfo_b = chkVFOBTX.Checked;
            _slider_context++;
            foreach (SliderSource source in _container_sliders)
                source?.ContextChanged();
        }

        private void sliderBandChanged(int rx, Band previous, Band current) => _slider_context++;
        private void sliderProfileChanged(string previous, string current) => _slider_context++;
        private void sliderMoxChanged(int rx, bool old_mox, bool new_mox) => sliderContextChanged(null, EventArgs.Empty);

        internal void BindContainerSlider(int index, Action redraw, bool attach)
        {
            if (index < 0 || IsDisposed) return;
            if (ptbAF.InvokeRequired)
            {
                ptbAF.BeginInvoke(new Action<int, Action, bool>(BindContainerSlider), index, redraw, attach);
                return;
            }
            if (_container_sliders == null) _container_sliders = new SliderSource[SliderOptions.Length, 2];
            if (attach && ++_slider_bindings == 1)
            {
                _slider_vfo_b = chkVFOBTX.Checked;
                chkVFOBTX.CheckedChanged += sliderContextChanged;
                chkVFOSplit.CheckedChanged += sliderContextChanged;
                chkVAC2.CheckedChanged += sliderContextChanged;
                chkTUN.CheckedChanged += sliderContextChanged;
                chk2TONE.CheckedChanged += sliderContextChanged;
                BandChangeHandlers += sliderBandChanged;
                TXProfileChangedHandlers += sliderProfileChanged;
                chkRX2.CheckedChanged += sliderContextChanged;
                chkPower.CheckedChanged += sliderContextChanged;
                chkEnableMultiRX.CheckedChanged += sliderContextChanged;
                MoxChangeHandlers += sliderMoxChanged;
            }
            int key = sliderKey(index);
            SliderOption option = SliderOptions[key];
            for (int i = 0; i < (option.Second == null ? 1 : 2); i++)
            {
                SliderSource source = _container_sliders[key, i];
                if (attach)
                {
                    if (source == null)
                        _container_sliders[key, i] = source = new SliderSource(this, option, option.Second == null ? 0 : i + 1);
                    source.Changed += redraw;
                }
                else if (source != null)
                {
                    source.Changed -= redraw;
                    if (source.Unused)
                    {
                        source.Detach();
                        _container_sliders[key, i] = null;
                    }
                }
            }
            if (!attach && --_slider_bindings == 0)
            {
                chkVFOBTX.CheckedChanged -= sliderContextChanged;
                chkVFOSplit.CheckedChanged -= sliderContextChanged;
                chkVAC2.CheckedChanged -= sliderContextChanged;
                chkTUN.CheckedChanged -= sliderContextChanged;
                chk2TONE.CheckedChanged -= sliderContextChanged;
                BandChangeHandlers -= sliderBandChanged;
                TXProfileChangedHandlers -= sliderProfileChanged;
                chkRX2.CheckedChanged -= sliderContextChanged;
                chkPower.CheckedChanged -= sliderContextChanged;
                chkEnableMultiRX.CheckedChanged -= sliderContextChanged;
                MoxChangeHandlers -= sliderMoxChanged;
            }
            redraw();
        }

        private static int sliderKey(int index) => SliderOptions[index].Id == "dexp" ? _vox_index : index;
        private static readonly int _vox_index = Array.FindIndex(SliderOptions, option => option.Id == "vox");

        internal SliderSource GetContainerSlider(int index, int rx) =>
            index < 0 ? null : _container_sliders?[sliderKey(index), SliderOptions[index].Second != null && rx == 2 ? 1 : 0];
    }
}
