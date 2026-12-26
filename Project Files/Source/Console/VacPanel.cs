/*  VacPanel.cs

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

// MW0LGE(ai) Keep the original VAC tabs and shortcuts. New routing is opt-in.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Thetis
{
    public sealed partial class VacPanel : UserControl
    {
        private Setup _setup;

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

        public VacPanel()
        {
            InitializeComponent();
        }

        // MW0LGE(ai) Only attach to live routing after Setup has loaded the saved cables.
        internal void Bind(Setup setup)
        {
            _setup = setup;
            _add.Click += (s, e) => edit(false, true);
            _help.SetToolTip(_add, "Create a new cable and choose its audio devices and sources.");
            _edit.Click += (s, e) => edit(false, false);
            _help.SetToolTip(_edit, "Change the selected cable. You can also double-click its row.");
            _copy.Click += (s, e) => edit(true, true);
            _help.SetToolTip(_copy, "Copy this cable into a new, disabled cable. Automatic routes use the current split and monitor settings.");
            _remove.Click += (s, e) => remove();
            _help.SetToolTip(_remove, "Delete this extra cable. Choose another transmit input first if this cable supplies the transmitter.");
            _enable.Click += (s, e) => toggle();
            _help.SetToolTip(_enable, "Turn this cable on or off without losing its settings. A disabled transmit input gives silence.");
            _statistics.Click += (s, e) => statistics();
            _help.SetToolTip(_statistics, "See audio delays and check for gaps or lost audio on this cable.");
            _optimise.Click += (s, e) => _setup.OptimiseVac(selected());
            _help.SetToolTip(_optimise, "Choose a clock preset or test the clock and latency separately while receiving.");
            _reset.Click += (s, e) => resetRouting();
            _help.SetToolTip(_reset, "Restore automatic routing for VAC1 or VAC2 and clear its custom mix. Device and latency settings stay the same.");
            const string tx_tip = "Choose what feeds the transmitter. Automatic follows the original VAC1 and VAC2 split rules.\nTo use a specific cable, enable its input first. Avoid sending its output back to the same input.";
            _help.SetToolTip(_tx, tx_tip);
            _help.SetToolTip(lblTransmit, tx_tip);
            _help.SetToolTip(lblPriority, "While a TCI client supplies transmit audio, it takes priority over the input chosen here.");
            _help.SetToolTip(_hint, "RX and TX show when audio goes out of the cable. Choose the transmit input separately.");
            for (int i = 0; i < _grid.Columns.Count - 2; i++)
            {
                DataGridViewColumn col = _grid.Columns[i + 2];
                col.ToolTipText = i == 8 ? "Raw receiver samples for another SDR program. IQ uses both channels and replaces the audio mix." : VacRouter.Sources[i] + "\n" + SourceTips[i];
            }
            _grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) edit(false, false); };
            _grid.CurrentCellChanged += (s, e) => updateButtons(); // MW0LGE(ai) SelectionChanged still reports the previous cable.
            _tx.SelectionChangeCommitted += (s, e) =>
            {
                if (!canChange()) { reload(); return; }
                VacLayout next = VacRouter.Copy(VacRouter.Layout);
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
                if (_setup != null) VacRouter.Changed -= reload;
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        private sealed class Choice
        {
            internal int Id;
            internal string Text;
            public override string ToString() { return Text; }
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
            VacLayout layout = VacRouter.Layout;
            for (int i = 0; i < VacRouter.Count; i++)
            {
                VacCable cable = layout.Cables[i];
                if (cable == null) continue;
                string name = (i + 1) + "   " + cable.Name;
                if (cable.Direction != VacDirection.Output) _tx.Items.Add(new Choice { Id = i, Text = name });
                DataGridViewRow row = _grid.Rows[_grid.Rows.Add(name, VacRouter.Status(i))];
                row.Tag = i;
                // MW0LGE(ai) Include automatic and unused cells, as well as custom routes.
                foreach (DataGridViewCell cell in row.Cells) cell.ToolTipText = cell.OwningColumn.ToolTipText;
                row.Cells[0].ToolTipText = i < 2 ? "Device settings are on the VAC" + (i + 1) + " tab." :
                    cable.Host + (cable.Direction == VacDirection.Output ? "" : "\nFrom " + cable.Input) +
                    (cable.Direction == VacDirection.Input ? "" : "\nTo " + cable.Output);
                bool iq = i == 0 ? Audio.VACOutputIQ : i == 1 ? Audio.VAC2OutputIQ : cable.Format != VacFormat.Audio;
                if (cable.Direction == VacDirection.Input)
                {
                    row.Cells[2].Value = "Input";
                    row.Cells[2].ToolTipText = "This cable only brings audio into Thetis. Choose it under Transmit input to use it.";
                }
                else if (iq) row.Cells[10].Value = i == 1 || cable.Format == VacFormat.RX2_IQ ? "RX2" : "RX1";
                else if (!cable.Matrix)
                {
                    row.Cells[i == 0 ? 2 : 4].Value = "Auto";
                    if (i == 0) { row.Cells[3].Value = "Auto"; row.Cells[5].Value = "Auto"; }
                }
                else for (int j = 0; j < cable.Paths.Length; j++)
                {
                    VacPath p = cable.Paths[j];
                    if (p.When == VacGate.Off) continue;
                    DataGridViewCell cell = row.Cells[j + 2];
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
            VacLayout original = VacRouter.Layout;
            if (MessageBox.Show(this, "Restore automatic routing for VAC" + (id + 1) +
                " and clear its custom source settings?", "VAC routing", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            if (VacRouter.Layout != original || !canChange()) return;
            VacLayout next = VacRouter.Copy(original);
            VacCable defaults = VacCable.Create(id);
            next.Cables[id].Matrix = defaults.Matrix;
            next.Cables[id].Paths = defaults.Paths;
            VacRouter.Apply(next);
        }

        private void remove()
        {
            int id = selected();
            if (id < 2 || id == VacRouter.Layout.TX || !canChange()) return;
            VacLayout next = VacRouter.Copy(VacRouter.Layout);
            VacLayout original = VacRouter.Layout;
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
            VacLayout original = VacRouter.Layout;
            // MW0LGE(ai) Copy the active routing and the original device controls.
            VacCable cable = duplicate ? original.Cables[source].Duplicate(source, id, _setup.TXAF) :
                add ? VacCable.Create(id) : VacRouter.Copy(original.Cables[source]);
            if (duplicate && source < 2) _setup.CopyVacDevice(source, cable);
            using (VacEditor editor = new VacEditor(id, cable, id == original.TX))
            {
                if (editor.ShowDialog(this) != DialogResult.OK || !canChange()) return;
                if (VacRouter.Layout != original)
                {
                    MessageBox.Show(this, "The VAC settings changed while editing. Please open the cable again.");
                    return;
                }
                VacLayout next = VacRouter.Copy(original);
                next.Cables[id] = cable;
                VacRouter.Apply(next);
                foreach (DataGridViewRow row in _grid.Rows)
                    if ((int)row.Tag == id) _grid.CurrentCell = row.Cells[0];
            }
        }

        private void statistics()
        {
            int id = selected();
            using (VacStatistics form = new VacStatistics(_setup, id)) form.ShowDialog(this);
        }
    }
}
