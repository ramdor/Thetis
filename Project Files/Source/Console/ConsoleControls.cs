/*  ConsoleControls.cs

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

// MW0LGE(ai) Bind grouped container controls to the same controls used by the console.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Thetis
{
    public partial class Console
    {
        private event Action _container_att_changed;

        internal sealed class ControlGroup
        {
            internal sealed class Cell
            {
                internal Control Control;
                internal string Text, Help;
                internal bool Enabled, Selected, Warning, Choice, ReadOnly;
                internal float Left, Right;
                internal int Line;
                internal Action Click;
            }

            private readonly Console _radio;
            private readonly Action _redraw;
            private readonly HashSet<Control> _watched = new HashSet<Control>();
            private volatile bool _removed;
            private volatile Cell[] _cells = Array.Empty<Cell>();
            internal Cell[] Cells => _cells;
            internal readonly MeterType Type;
            internal int Lines;
            private int _receiver = 1;

            // MW0LGE(ai) The shared TX filter follows the selected RX row(s).
            internal void SelectReceiver(int choice, int container_rx)
            {
                if (Type != MeterType.FILTER_EDGES && Type != MeterType.ATTENUATOR) return;
                int receiver = choice == 0 ? (container_rx == 2 ? 2 : 1) : choice;
                if (_receiver == receiver) return;
                _receiver = receiver;
                Lines = (Type == MeterType.FILTER_EDGES ? 2 : 1) + (receiver == 3 ? 1 : 0);
                if (_radio != null) refresh();
            }

            internal ControlGroup(Console radio, MeterType type, Action redraw)
            {
                _radio = radio;
                Type = type;
                _redraw = redraw;
                switch (type)
                {
                    case MeterType.FM_CONTROLS: Lines = 3; break;
                    case MeterType.FILTER_EDGES:
                    case MeterType.RIT_XIT:
                    case MeterType.CW_CONTROLS:
                    case MeterType.QUICK_MEMORY: Lines = 2; break;
                    default: Lines = 1; break;
                }
                bind(true);
            }

            internal void Detach()
            {
                _removed = true;
                bind(false);
            }

            // Bind/unbind on the UI thread. The renderer reads only published snapshots.
            private void bind(bool attach)
            {
                if (_radio == null || _radio.IsDisposed || _radio.Disposing || (attach && _removed)) return;
                if (_radio.InvokeRequired)
                {
                    _radio.BeginInvoke(new Action<bool>(bind), attach);
                    return;
                }
                if (attach)
                {
                    refresh();
                    foreach (Cell field in Cells) _watched.Add(field.Control);
                    _watched.Add(_radio.chkRX2);
                    _watched.Add(_radio.chkVFOBTX);
                    _watched.Add(_radio.chkTUN);
                    _watched.Add(_radio.chk2TONE);
                    // MW0LGE(ai) A receiver change can switch the controls after the initial bind.
                    if (Type == MeterType.FILTER_EDGES)
                    {
                        _watched.Add(_radio.udFilterLow);
                        _watched.Add(_radio.udFilterHigh);
                        _watched.Add(_radio.udRX2FilterLow);
                        _watched.Add(_radio.udRX2FilterHigh);
                    }
                    if (Type == MeterType.ATTENUATOR)
                    {
                        _watched.Add(_radio.comboPreamp);
                        _watched.Add(_radio.comboRX2Preamp);
                        _watched.Add(_radio.udRX1StepAttData);
                        _watched.Add(_radio.udRX2StepAttData);
                        _watched.Add(_radio.udTXStepAttData);
                        _radio._container_att_changed += refresh;
                        _radio.StepAttEnabledChangedHandlers += stateChanged;
                    }
                    if (Type == MeterType.DIGITAL_VAC) _watched.Add(_radio.chkVAC2);
                    if (Type == MeterType.CW_CONTROLS) _radio.chkQSK.TextChanged += changed;
                    _radio.MoxChangeHandlers += stateChanged;
                    _radio.AudioProcessingChangedHandlers += audioChanged;
                    _radio.ModeChangeHandlers += modeChanged;
                    _radio.BandChangeHandlers += bandChanged;
                }
                else
                {
                    if (Type == MeterType.CW_CONTROLS) _radio.chkQSK.TextChanged -= changed;
                    _radio._container_att_changed -= refresh;
                    _radio.StepAttEnabledChangedHandlers -= stateChanged;
                    _radio.MoxChangeHandlers -= stateChanged;
                    _radio.AudioProcessingChangedHandlers -= audioChanged;
                    _radio.ModeChangeHandlers -= modeChanged;
                    _radio.BandChangeHandlers -= bandChanged;
                }
                foreach (Control control in _watched)
                {
                    if (control == null) continue;
                    if (attach) control.EnabledChanged += changed;
                    else control.EnabledChanged -= changed;
                    if (control is NumericUpDown number)
                    {
                        if (attach) number.ValueChanged += changed;
                        else number.ValueChanged -= changed;
                    }
                    else if (control is CheckBox check)
                    {
                        if (attach) check.CheckStateChanged += changed;
                        else check.CheckStateChanged -= changed;
                    }
                    else if (control is RadioButton button)
                    {
                        if (attach) button.CheckedChanged += changed;
                        else button.CheckedChanged -= changed;
                    }
                    else if (control is ComboBox combo)
                    {
                        if (attach) combo.SelectedIndexChanged += changed;
                        else combo.SelectedIndexChanged -= changed;
                    }
                    else if (control is TextBox)
                    {
                        if (attach) control.TextChanged += changed;
                        else control.TextChanged -= changed;
                    }
                }
                if (!attach) _watched.Clear();
            }

            private void changed(object sender, EventArgs e) => refresh();
            private void stateChanged(int rx, bool previous, bool current) => refresh();
            private void bandChanged(int rx, Band previous, Band current) => refresh();
            private void modeChanged(int rx, DSPMode previous, DSPMode current, Band old_band, Band new_band) => refresh();

            // CAT/TCI and VAC optimisation can release their locks after MOX has already dropped.
            private volatile bool _ptt_lock;
            private bool pttLock => _radio.CATPTT || _radio.TCIPTT || VacOptimiser.Active;
            private void audioChanged()
            {
                if (_ptt_lock != pttLock) refresh();
            }

            private bool transmitting => _radio.ContainerTXActive || _radio.TUN || _radio.TwoTone ||
                _radio.CATPTT || _radio.TCIPTT;

            private bool locked()
            {
                switch (Type)
                {
                    case MeterType.FM_CONTROLS:
                        return _radio._rx1_dsp_mode != DSPMode.FM || transmitting;
                    case MeterType.CW_CONTROLS:
                        return (_radio._rx1_dsp_mode != DSPMode.CWL && _radio._rx1_dsp_mode != DSPMode.CWU) || transmitting;
                    case MeterType.DIGITAL_VAC:
                        return transmitting || VacOptimiser.Active;
                    case MeterType.QUICK_MEMORY:
                        return transmitting;
                    default: return false;
                }
            }

            private void refresh()
            {
                Console c = _radio;
                if (_removed || c.IsDisposed || c.Disposing) return;
                if (c.InvokeRequired)
                {
                    c.BeginInvoke(new Action(refresh));
                    return;
                }

                _ptt_lock = pttLock;
                List<Cell> fields = new List<Cell>();
                int line = 0, start = 0;
                bool available = !locked();
                void add(Control control, string text, float weight = 1f, Action click = null,
                    bool enabled = true, bool selected = false, string help = null)
                {
                    fields.Add(new Cell
                    {
                        Control = control, Text = text, Right = weight, Click = click, Help = help,
                        ReadOnly = control == c.txtMemoryQuick,
                        Enabled = available && enabled && control.Enabled,
                        Choice = control is ComboBox || control == c.ucQuickRecallPad.ListButton,
                        Selected = selected || (control is CheckBox check && check.Checked) ||
                            (control is RadioButton button && button.Checked)
                    });
                }
                void finish()
                {
                    float total = 0;
                    for (int i = start; i < fields.Count; i++) total += fields[i].Right;
                    float left = 0;
                    for (int i = start; i < fields.Count; i++)
                    {
                        fields[i].Line = line;
                        fields[i].Left = left / total;
                        left += fields[i].Right;
                        fields[i].Right = left / total;
                    }
                    start = fields.Count;
                    line++;
                }
                void number(NumericUpDown value, string prefix, string units, float weight = 1f, bool enabled = true)
                {
                    add(value, prefix + value.Value.ToString("F" + value.DecimalPlaces) + units, weight, enabled: enabled);
                }
                void filter(NumericUpDown low, NumericUpDown high, string name, bool enabled)
                {
                    number(low, name + " Lo ", "", enabled: enabled);
                    number(high, "Hi ", "", enabled: enabled);
                }
                void attenuator(bool second)
                {
                    bool present = !second || (c._rx2_preamp_present && c.rx2_enabled);
                    bool step = second ? c._rx2_step_att_enabled : c._rx1_step_att_enabled;
                    bool tx = c._mox && c.m_bATTonTX && (c.VFOBTX && c.rx2_enabled) == second;
                    bool warning = second ? c._auto_att_applied_rx2 : c._auto_att_applied_rx1;
                    string prefix = second ? "RX2 " : "RX1 ";
                    add(second ? c.lblRX2Preamp : c.lblPreamp, prefix + (step ? "S-ATT" : "ATT"), 1.25f,
                        () =>
                        {
                            if (second) c.lblRX2Preamp_MouseDoubleClick(null, null);
                            else c.lblPreamp_MouseDoubleClick(null, null);
                        }, present && !transmitting && HardwareSpecific.Model != HPSDRModel.HPSDR, step,
                        "Switch between fixed and step attenuation.");
                    if (tx) number(c.udTXStepAttData, "TX ", " dB", 1.3f);
                    else if (step) number(second ? c.udRX2StepAttData : c.udRX1StepAttData, "", " dB", 1.3f, present);
                    else
                    {
                        ComboBox combo = second ? c.comboRX2Preamp : c.comboPreamp;
                        add(combo, combo.Text, 1.3f, enabled: present, help: "Select the fixed attenuation for this receiver.");
                    }
                    add(second ? c.pbAutoAttWarningRX2 : c.pbAutoAttWarningRX1, warning ? "AUTO !" : "Auto", 0.9f,
                        enabled: false, help: "Lights when Thetis has automatically applied attenuation.");
                    fields[fields.Count - 1].Warning = present && warning;
                    finish();
                }

                switch (Type)
                {
                    case MeterType.RIT_XIT:
                        add(c.chkRIT, "RIT");
                        number(c.udRIT, "", " Hz", 2f);
                        add(c.btnRITReset, "Zero", click: () => c.btnRITReset_Click(c.btnRITReset, EventArgs.Empty));
                        finish();
                        add(c.chkXIT, "XIT");
                        number(c.udXIT, "", " Hz", 2f);
                        add(c.btnXITReset, "Zero", click: () => c.btnXITReset_Click(c.btnXITReset, EventArgs.Empty));
                        finish();
                        break;
                    case MeterType.FILTER_EDGES:
                        if (_receiver != 2)
                        {
                            filter(c.udFilterLow, c.udFilterHigh, "RX1", true);
                            finish();
                        }
                        if (_receiver != 1)
                        {
                            filter(c.udRX2FilterLow, c.udRX2FilterHigh, "RX2", c.rx2_enabled);
                            finish();
                        }
                        filter(c.udTXFilterLow, c.udTXFilterHigh, "TX", true);
                        add(c.chkShowTXFilter, "Show", 0.65f);
                        finish();
                        break;
                    case MeterType.FM_CONTROLS:
                        add(c.chkFMTXSimplex, "Simplex", 1.4f);
                        add(c.chkFMTXLow, "-", 0.55f);
                        add(c.chkFMTXHigh, "+", 0.55f);
                        add(c.chkFMTXRev, "Rev", 0.8f);
                        number(c.udFMOffset, "", " MHz", 1.85f);
                        finish();
                        add(c.radFMDeviation2kHz, "2.5k");
                        add(c.radFMDeviation5kHz, "5k");
                        add(c.chkFMCTCSS, "CTCSS", 1.4f);
                        add(c.comboFMCTCSS, c.comboFMCTCSS.Text == "" ? "-" : c.comboFMCTCSS.Text + " Hz", 1.8f);
                        finish();
                        add(c.btnFMMemory, "Memory", 1.5f, () => c.btnFMMemory_Click(c.btnFMMemory, EventArgs.Empty));
                        add(c.btnFMMemoryDown, "<", 0.5f, () => c.btnFMMemoryDown_Click(c.btnFMMemoryDown, EventArgs.Empty));
                        add(c.comboFMMemory, c.comboFMMemory.Text, 2.4f, help: "Select a saved memory to recall its frequency and settings.");
                        add(c.btnFMMemoryUp, ">", 0.5f, () => c.btnFMMemoryUp_Click(c.btnFMMemoryUp, EventArgs.Empty));
                        finish();
                        break;
                    case MeterType.CW_CONTROLS:
                        number(c.udCWPitch, "Pitch ", " Hz", 1.6f);
                        add(c.chkQSK, c.chkQSK.Text,
                            help: "Cycle between manual, semi and full break-in.");
                        number(c.udCWBreakInDelay, "Delay ", " ms", 1.6f);
                        finish();
                        add(c.chkCWIambic, "Iambic");
                        add(c.chkCWSidetone, "Sidetone", 1.2f);
                        add(c.chkShowCWZero, "Zero");
                        add(c.chkShowTXCWFreq, "TX Freq");
                        finish();
                        break;
                    case MeterType.DIGITAL_VAC:
                        bool vac2 = c.chkRX2.Checked && c.chkVAC2.Checked && c.chkVFOBTX.Checked;
                        add(c.comboVACSampleRate, (vac2 ? "VAC2  " : "VAC1  ") + c.comboVACSampleRate.Text + " Hz", 2.2f);
                        add(c.chkVACStereo, c.chkVACStereo.Checked ? "Stereo" : "Mono");
                        finish();
                        break;
                    case MeterType.QUICK_MEMORY:
                        add(c.btnMemoryQuickSave, "Save", click: () => c.btnMemoryQuickSave_Click(c.btnMemoryQuickSave, EventArgs.Empty));
                        add(c.txtMemoryQuick, c.txtMemoryQuick.Text, 2f, enabled: false, help: "Frequency saved in quick memory.");
                        add(c.btnMemoryQuickRestore, "Restore", 1.2f, () => c.btnMemoryQuickRestore_Click(c.btnMemoryQuickRestore, EventArgs.Empty));
                        finish();
                        add(c.ucQuickRecallPad.PreviousButton, "Previous", click: () => c.ucQuickRecallPad.RecallPrevious());
                        add(c.ucQuickRecallPad.ListButton, "Recall list", 1.35f);
                        add(c.ucQuickRecallPad.NextButton, "Next", click: () => c.ucQuickRecallPad.RecallNext());
                        finish();
                        break;
                    case MeterType.ATTENUATOR:
                        if (_receiver != 2) attenuator(false);
                        if (_receiver != 1) attenuator(true);
                        break;
                }
                _cells = fields.ToArray();
                _redraw();
            }

            internal string Tip(int index)
            {
                Cell[] cells = Cells;
                if (index < 0 || index >= cells.Length) return null;
                Cell cell = cells[index];
                string tip = cell.Help ?? _radio.ContainerTips.GetToolTip(cell.Control);
                if (string.IsNullOrWhiteSpace(tip)) tip = cell.Text;
                if (cell.Control is NumericUpDown) tip += "\nClick to enter a value or use the mouse wheel.";
                if (Type == MeterType.FM_CONTROLS && _radio._rx1_dsp_mode != DSPMode.FM)
                    tip += "\nSelect FM on RX1 to use these controls.";
                if (Type == MeterType.CW_CONTROLS && _radio._rx1_dsp_mode != DSPMode.CWL && _radio._rx1_dsp_mode != DSPMode.CWU)
                    tip += "\nSelect CW on RX1 to use these controls.";
                return tip;
            }

            internal bool Current(Cell cell)
            {
                return !_removed && cell != null && cell.Enabled && !_radio.initializing && !_radio.IsDisposed &&
                    !_radio.IsSetupFormNull && !_radio.RestoringTXProfiles && !cell.Control.IsDisposed &&
                    cell.Control.Enabled && Array.IndexOf(Cells, cell) >= 0 && !locked();
            }

            internal void Press(Cell cell)
            {
                if (!Current(cell)) return;
                if (cell.Click != null) cell.Click();
                else if (cell.Control is RadioButton button) button.Checked = true;
                else if (cell.Control is CheckBox check)
                {
                    if (check == _radio.chkFMTXLow || check == _radio.chkFMTXSimplex || check == _radio.chkFMTXHigh)
                        check.Checked = true;
                    else if (check.ThreeState) check.CheckState = (CheckState)(((int)check.CheckState + 1) % 3);
                    else check.Checked = !check.Checked;
                }
            }

            internal void Wheel(int index, int direction)
            {
                Cell[] cells = Cells;
                if (index < 0 || index >= cells.Length || !(cells[index].Control is NumericUpDown number)) return;
                SetNumber(cells[index], number.Value + number.Increment * direction);
            }

            internal bool SetNumber(Cell cell, decimal value)
            {
                if (!Current(cell) || !(cell.Control is NumericUpDown number) ||
                    value < number.Minimum || value > number.Maximum || decimal.Round(value, number.DecimalPlaces) != value)
                    return false;
                Console c = _radio;
                if (number == c.udFilterLow && value > c.udFilterHigh.Value - 10 ||
                    number == c.udFilterHigh && value < c.udFilterLow.Value + 10 ||
                    number == c.udRX2FilterLow && value > c.udRX2FilterHigh.Value - 10 ||
                    number == c.udRX2FilterHigh && value < c.udRX2FilterLow.Value + 10) return false;

                if (number == c.udTXFilterLow || number == c.udTXFilterHigh)
                {
                    decimal low = number == c.udTXFilterLow ? value : c.udTXFilterLow.Value;
                    decimal high = number == c.udTXFilterHigh ? value : c.udTXFilterHigh.Value;
                    if (c.CurrentDSPhasTwoSidebands(0, true) ? value < 10 : high - low < 100) return false;
                }
                // MW0LGE(ai) A hidden RX edge cannot receive focus. Use the same override as LostFocus.
                bool previous = c._filter_console_controls_force_update;
                try
                {
                    if (number == c.udFilterLow || number == c.udFilterHigh ||
                        number == c.udRX2FilterLow || number == c.udRX2FilterHigh)
                        c._filter_console_controls_force_update = true;
                    number.Value = value;
                }
                finally { c._filter_console_controls_force_update = previous; }
                return true;
            }

            // The list is read when opened. No change is made until the user actually selects an entry.
            internal void Choices(Cell cell, ContextMenuStrip menu, Func<bool> shown)
            {
                if (!Current(cell)) return;
                if (cell.Control is ComboBox combo)
                {
                    for (int i = 0; i < combo.Items.Count; i++)
                    {
                        int index = i;
                        object entry = combo.Items[index];
                        string text = combo.GetItemText(entry);
                        ToolStripMenuItem option = new ToolStripMenuItem(text.Replace("&", "&&")) { Checked = index == combo.SelectedIndex };
                        option.Click += (sender, e) =>
                        {
                            if (shown() && Current(cell) && index < combo.Items.Count && Equals(combo.Items[index], entry) &&
                                combo.GetItemText(entry) == text && combo.SelectedIndex != index)
                                combo.SelectedIndex = index;
                        };
                        menu.Items.Add(option);
                    }
                }
                else if (cell.Control == _radio.ucQuickRecallPad.ListButton)
                    _radio.ucQuickRecallPad.AddContainerEntries(menu, () => shown() && Current(cell));
            }
        }
    }
}
