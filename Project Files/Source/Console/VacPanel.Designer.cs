/*  VacPanel.Designer.cs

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

// MW0LGE(ai) WinForms layout.
namespace Thetis
{
    partial class VacPanel
    {
        private System.ComponentModel.IContainer components = null;

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this._help = new System.Windows.Forms.ToolTip(this.components);
            this._timer = new System.Windows.Forms.Timer(this.components);
            this._grid = new System.Windows.Forms.DataGridView();
            this.cable = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.source0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.source1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.source2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.source3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.source4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.source5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.source6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.source7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.source8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.buttons = new System.Windows.Forms.FlowLayoutPanel();
            this._add = new System.Windows.Forms.Button();
            this._edit = new System.Windows.Forms.Button();
            this._copy = new System.Windows.Forms.Button();
            this._remove = new System.Windows.Forms.Button();
            this._enable = new System.Windows.Forms.Button();
            this._statistics = new System.Windows.Forms.Button();
            this._optimise = new System.Windows.Forms.Button();
            this._reset = new System.Windows.Forms.Button();
            this.bottom = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTransmit = new System.Windows.Forms.Label();
            this._tx = new System.Windows.Forms.ComboBox();
            this.lblPriority = new System.Windows.Forms.Label();
            this._hint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
            this.buttons.SuspendLayout();
            this.bottom.SuspendLayout();
            this.SuspendLayout();
            //
            // _help
            //
            this._help.AutoPopDelay = 15000;
            //
            // _timer
            //
            this._timer.Interval = 500;
            //
            // _grid
            //
            this._grid.Name = "_grid";
            this._grid.AllowUserToAddRows = false;
            this._grid.AllowUserToDeleteRows = false;
            this._grid.AllowUserToResizeRows = false;
            this._grid.BackgroundColor = System.Drawing.SystemColors.Window;
            this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grid.RowHeadersVisible = false;
            this._grid.MultiSelect = false;
            this._grid.ReadOnly = true;
            this._grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.cable,
                this.status,
                this.source0,
                this.source1,
                this.source2,
                this.source3,
                this.source4,
                this.source5,
                this.source6,
                this.source7,
                this.source8 });
            //
            // cable
            //
            this.cable.HeaderText = "Cable";
            this.cable.Name = "cable";
            this.cable.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.cable.Width = 128;
            this.cable.ToolTipText = "Select a cable or double-click to edit it.";
            //
            // status
            //
            this.status.HeaderText = "Status";
            this.status.Name = "status";
            this.status.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.status.Width = 83;
            this.status.ToolTipText = "Running means the device is open. Standby means the radio is off. If disconnected, check the device and re-enable the cable.";
            //
            // source0
            //
            this.source0.HeaderText = "RX1";
            this.source0.Name = "source0";
            this.source0.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.source0.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.source0.MinimumWidth = 42;
            //
            // source1
            //
            this.source1.HeaderText = "Sub";
            this.source1.Name = "source1";
            this.source1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.source1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.source1.MinimumWidth = 42;
            //
            // source2
            //
            this.source2.HeaderText = "RX2";
            this.source2.Name = "source2";
            this.source2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.source2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.source2.MinimumWidth = 42;
            //
            // source3
            //
            this.source3.HeaderText = "MON";
            this.source3.Name = "source3";
            this.source3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.source3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.source3.MinimumWidth = 42;
            //
            // source4
            //
            this.source4.HeaderText = "Mic";
            this.source4.Name = "source4";
            this.source4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.source4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.source4.MinimumWidth = 42;
            //
            // source5
            //
            this.source5.HeaderText = "TX in";
            this.source5.Name = "source5";
            this.source5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.source5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.source5.MinimumWidth = 42;
            //
            // source6
            //
            this.source6.HeaderText = "Spkr";
            this.source6.Name = "source6";
            this.source6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.source6.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.source6.MinimumWidth = 42;
            //
            // source7
            //
            this.source7.HeaderText = "CW";
            this.source7.Name = "source7";
            this.source7.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.source7.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.source7.MinimumWidth = 42;
            //
            // source8
            //
            this.source8.HeaderText = "IQ";
            this.source8.Name = "source8";
            this.source8.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.source8.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.source8.MinimumWidth = 42;
            //
            // buttons
            //
            this.buttons.Name = "buttons";
            this.buttons.Dock = System.Windows.Forms.DockStyle.Top;
            this.buttons.Size = new System.Drawing.Size(712, 35);
            this.buttons.WrapContents = false;
            this.buttons.Controls.Add(this._add);
            this.buttons.Controls.Add(this._edit);
            this.buttons.Controls.Add(this._copy);
            this.buttons.Controls.Add(this._remove);
            this.buttons.Controls.Add(this._enable);
            this.buttons.Controls.Add(this._statistics);
            this.buttons.Controls.Add(this._optimise);
            this.buttons.Controls.Add(this._reset);
            //
            // _add
            //
            this._add.Name = "_add";
            this._add.AutoSize = true;
            this._add.Size = new System.Drawing.Size(75, 25);
            this._add.Text = "Add";
            this._add.UseVisualStyleBackColor = true;
            this._add.TabIndex = 0;
            //
            // _edit
            //
            this._edit.Name = "_edit";
            this._edit.AutoSize = true;
            this._edit.Size = new System.Drawing.Size(75, 25);
            this._edit.Text = "Edit";
            this._edit.UseVisualStyleBackColor = true;
            this._edit.TabIndex = 1;
            //
            // _copy
            //
            this._copy.Name = "_copy";
            this._copy.AutoSize = true;
            this._copy.Size = new System.Drawing.Size(75, 25);
            this._copy.Text = "Duplicate";
            this._copy.UseVisualStyleBackColor = true;
            this._copy.TabIndex = 2;
            //
            // _remove
            //
            this._remove.Name = "_remove";
            this._remove.AutoSize = true;
            this._remove.Size = new System.Drawing.Size(75, 25);
            this._remove.Text = "Remove";
            this._remove.UseVisualStyleBackColor = true;
            this._remove.TabIndex = 3;
            //
            // _enable
            //
            this._enable.Name = "_enable";
            this._enable.AutoSize = true;
            this._enable.Size = new System.Drawing.Size(75, 25);
            this._enable.Text = "Enable";
            this._enable.UseVisualStyleBackColor = true;
            this._enable.TabIndex = 4;
            //
            // _statistics
            //
            this._statistics.Name = "_statistics";
            this._statistics.AutoSize = true;
            this._statistics.Size = new System.Drawing.Size(75, 25);
            this._statistics.Text = "Statistics";
            this._statistics.UseVisualStyleBackColor = true;
            this._statistics.TabIndex = 5;
            //
            // _optimise
            //
            this._optimise.Name = "_optimise";
            this._optimise.AutoSize = true;
            this._optimise.Size = new System.Drawing.Size(75, 25);
            this._optimise.Text = "Optimise...";
            this._optimise.UseVisualStyleBackColor = true;
            this._optimise.TabIndex = 6;
            //
            // _reset
            //
            this._reset.Name = "_reset";
            this._reset.AutoSize = true;
            this._reset.Size = new System.Drawing.Size(75, 25);
            this._reset.Text = "Reset to defaults";
            this._reset.UseVisualStyleBackColor = true;
            this._reset.TabIndex = 7;
            //
            // bottom
            //
            this.bottom.Name = "bottom";
            this.bottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bottom.Size = new System.Drawing.Size(712, 32);
            this.bottom.WrapContents = false;
            this.bottom.Controls.Add(this.lblTransmit);
            this.bottom.Controls.Add(this._tx);
            this.bottom.Controls.Add(this.lblPriority);
            //
            // lblTransmit
            //
            this.lblTransmit.Name = "lblTransmit";
            this.lblTransmit.AutoSize = true;
            this.lblTransmit.Text = "Transmit input";
            this.lblTransmit.Margin = new System.Windows.Forms.Padding(4, 7, 4, 0);
            //
            // _tx
            //
            this._tx.Name = "_tx";
            this._tx.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._tx.Size = new System.Drawing.Size(215, 21);
            //
            // lblPriority
            //
            this.lblPriority.Name = "lblPriority";
            this.lblPriority.AutoSize = true;
            this.lblPriority.Text = "TX audio from TCI takes priority.";
            this.lblPriority.Margin = new System.Windows.Forms.Padding(6, 7, 0, 0);
            //
            // _hint
            //
            this._hint.Name = "_hint";
            this._hint.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._hint.Size = new System.Drawing.Size(712, 23);
            this._hint.AutoEllipsis = true;
            //
            // VacPanel
            //
            this.Name = "VacPanel";
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Size = new System.Drawing.Size(712, 404);
            this.Controls.Add(this._grid);
            this.Controls.Add(this.buttons);
            this.Controls.Add(this.bottom);
            this.Controls.Add(this._hint);
            this.bottom.ResumeLayout(false);
            this.bottom.PerformLayout();
            this.buttons.ResumeLayout(false);
            this.buttons.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.ToolTip _help;
        private System.Windows.Forms.Timer _timer;
        private System.Windows.Forms.DataGridView _grid;
        private System.Windows.Forms.DataGridViewTextBoxColumn cable;
        private System.Windows.Forms.DataGridViewTextBoxColumn status;
        private System.Windows.Forms.DataGridViewTextBoxColumn source0;
        private System.Windows.Forms.DataGridViewTextBoxColumn source1;
        private System.Windows.Forms.DataGridViewTextBoxColumn source2;
        private System.Windows.Forms.DataGridViewTextBoxColumn source3;
        private System.Windows.Forms.DataGridViewTextBoxColumn source4;
        private System.Windows.Forms.DataGridViewTextBoxColumn source5;
        private System.Windows.Forms.DataGridViewTextBoxColumn source6;
        private System.Windows.Forms.DataGridViewTextBoxColumn source7;
        private System.Windows.Forms.DataGridViewTextBoxColumn source8;
        private System.Windows.Forms.FlowLayoutPanel buttons;
        private System.Windows.Forms.Button _add;
        private System.Windows.Forms.Button _edit;
        private System.Windows.Forms.Button _copy;
        private System.Windows.Forms.Button _remove;
        private System.Windows.Forms.Button _enable;
        private System.Windows.Forms.Button _statistics;
        private System.Windows.Forms.Button _optimise;
        private System.Windows.Forms.Button _reset;
        private System.Windows.Forms.FlowLayoutPanel bottom;
        private System.Windows.Forms.Label lblTransmit;
        private System.Windows.Forms.ComboBox _tx;
        private System.Windows.Forms.Label lblPriority;
        private System.Windows.Forms.Label _hint;
    }
}
