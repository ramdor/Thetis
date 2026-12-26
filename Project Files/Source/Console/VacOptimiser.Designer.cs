/*  VacOptimiser.Designer.cs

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
    partial class VacOptimiser
    {
        private System.ComponentModel.IContainer components = null;

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this._help = new System.Windows.Forms.ToolTip(this.components);
            this._timer = new System.Windows.Forms.Timer(this.components);
            this.page = new System.Windows.Forms.TableLayoutPanel();
            this.choices = new System.Windows.Forms.TableLayoutPanel();
            this.lblDirection = new System.Windows.Forms.Label();
            this._direction = new System.Windows.Forms.ComboBox();
            this.lblOptimise = new System.Windows.Forms.Label();
            this._mode = new System.Windows.Forms.ComboBox();
            this.lblClockPreset = new System.Windows.Forms.Label();
            this._preset = new System.Windows.Forms.ComboBox();
            this._hint = new System.Windows.Forms.Label();
            this._comparison = new System.Windows.Forms.DataGridView();
            this.colSetting = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCurrent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProposed = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._results = new System.Windows.Forms.DataGridView();
            this.colTest = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStart = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnder = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOver = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOther = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRingMs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDriverMs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotalMs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSwingPpm = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._progress = new System.Windows.Forms.ProgressBar();
            this._status = new System.Windows.Forms.Label();
            this.buttons = new System.Windows.Forms.FlowLayoutPanel();
            this._close = new System.Windows.Forms.Button();
            this._apply = new System.Windows.Forms.Button();
            this._start = new System.Windows.Forms.Button();
            this._extended = new System.Windows.Forms.CheckBox();
            this.page.SuspendLayout();
            this.choices.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._comparison)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._results)).BeginInit();
            this.buttons.SuspendLayout();
            this.SuspendLayout();
            //
            // _help
            //
            this._help.AutoPopDelay = 15000;
            //
            // _timer
            //
            this._timer.Interval = 250;
            //
            // page
            //
            this.page.Name = "page";
            this.page.ColumnCount = 1;
            this.page.Dock = System.Windows.Forms.DockStyle.Fill;
            this.page.Padding = new System.Windows.Forms.Padding(9);
            this.page.RowCount = 7;
            this.page.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.page.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.page.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.page.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 190F));
            this.page.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.page.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.page.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 47F));
            this.page.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.page.Controls.Add(this.choices, 0, 0);
            this.page.Controls.Add(this._hint, 0, 1);
            this.page.Controls.Add(this._comparison, 0, 2);
            this.page.Controls.Add(this._results, 0, 3);
            this.page.Controls.Add(this._progress, 0, 4);
            this.page.Controls.Add(this._status, 0, 5);
            this.page.Controls.Add(this.buttons, 0, 6);
            //
            // choices
            //
            this.choices.Name = "choices";
            this.choices.ColumnCount = 3;
            this.choices.Dock = System.Windows.Forms.DockStyle.Fill;
            this.choices.RowCount = 2;
            this.choices.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 1F));
            this.choices.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 1F));
            this.choices.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 1F));
            this.choices.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.choices.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.choices.Controls.Add(this.lblDirection, 0, 0);
            this.choices.Controls.Add(this._direction, 0, 1);
            this.choices.Controls.Add(this.lblOptimise, 1, 0);
            this.choices.Controls.Add(this._mode, 1, 1);
            this.choices.Controls.Add(this.lblClockPreset, 2, 0);
            this.choices.Controls.Add(this._preset, 2, 1);
            //
            // lblDirection
            //
            this.lblDirection.Name = "lblDirection";
            this.lblDirection.Text = "Direction";
            this.lblDirection.AutoSize = true;
            //
            // _direction
            //
            this._direction.Name = "_direction";
            this._direction.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._direction.Dock = System.Windows.Forms.DockStyle.Fill;
            this._direction.TabIndex = 0;
            //
            // lblOptimise
            //
            this.lblOptimise.Name = "lblOptimise";
            this.lblOptimise.Text = "Optimise";
            this.lblOptimise.AutoSize = true;
            //
            // _mode
            //
            this._mode.Name = "_mode";
            this._mode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._mode.Dock = System.Windows.Forms.DockStyle.Fill;
            this._mode.TabIndex = 1;
            this._mode.Items.AddRange(new object[] { "Clock matching", "Latency - ring buffer", "Latency - PortAudio" });
            //
            // lblClockPreset
            //
            this.lblClockPreset.Name = "lblClockPreset";
            this.lblClockPreset.Text = "Clock preset";
            this.lblClockPreset.AutoSize = true;
            //
            // _preset
            //
            this._preset.Name = "_preset";
            this._preset.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._preset.Dock = System.Windows.Forms.DockStyle.Fill;
            this._preset.TabIndex = 2;
            //
            // _hint
            //
            this._hint.Name = "_hint";
            this._hint.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // _comparison
            //
            this._comparison.Name = "_comparison";
            this._comparison.AllowUserToAddRows = false;
            this._comparison.AllowUserToDeleteRows = false;
            this._comparison.AllowUserToResizeRows = false;
            this._comparison.BackgroundColor = System.Drawing.SystemColors.Window;
            this._comparison.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this._comparison.Dock = System.Windows.Forms.DockStyle.Fill;
            this._comparison.RowHeadersVisible = false;
            this._comparison.ReadOnly = true;
            this._comparison.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._comparison.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._comparison.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colSetting,
                this.colCurrent,
                this.colProposed });
            //
            // colSetting
            //
            this.colSetting.HeaderText = "Setting";
            this.colSetting.Name = "colSetting";
            this.colSetting.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colSetting.ToolTipText = "Hover over a setting to see what it does.";
            this.colSetting.FillWeight = 150F;
            //
            // colCurrent
            //
            this.colCurrent.HeaderText = "Current";
            this.colCurrent.Name = "colCurrent";
            this.colCurrent.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colCurrent.ToolTipText = "Your original settings before the test.";
            //
            // colProposed
            //
            this.colProposed.HeaderText = "Proposed";
            this.colProposed.Name = "colProposed";
            this.colProposed.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colProposed.ToolTipText = "The preset, test or recommendation being shown. Only Apply saves a change.";
            //
            // _results
            //
            this._results.Name = "_results";
            this._results.AllowUserToAddRows = false;
            this._results.AllowUserToDeleteRows = false;
            this._results.AllowUserToResizeRows = false;
            this._results.BackgroundColor = System.Drawing.SystemColors.Window;
            this._results.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this._results.Dock = System.Windows.Forms.DockStyle.Fill;
            this._results.RowHeadersVisible = false;
            this._results.ReadOnly = true;
            this._results.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._results.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._results.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colTest,
                this.colStart,
                this.colUnder,
                this.colOver,
                this.colOther,
                this.colRingMs,
                this.colDriverMs,
                this.colTotalMs,
                this.colSwingPpm });
            //
            // colTest
            //
            this.colTest.HeaderText = "Test";
            this.colTest.Name = "colTest";
            this.colTest.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTest.ToolTipText = "Clock preset or requested delay. The Check row repeats the best result before recommending it.";
            this.colTest.FillWeight = 150F;
            //
            // colStart
            //
            this.colStart.HeaderText = "Start";
            this.colStart.Name = "colStart";
            this.colStart.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colStart.ToolTipText = "Errors before measuring, including the first 10 seconds. A setting with errors cannot win.";
            //
            // colUnder
            //
            this.colUnder.HeaderText = "Under";
            this.colUnder.Name = "colUnder";
            this.colUnder.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colUnder.ToolTipText = "Ring buffer underflows while measuring.";
            //
            // colOver
            //
            this.colOver.HeaderText = "Over";
            this.colOver.Name = "colOver";
            this.colOver.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colOver.ToolTipText = "Ring buffer overflows while measuring.";
            //
            // colOther
            //
            this.colOther.HeaderText = "Other";
            this.colOther.Name = "colOther";
            this.colOther.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colOther.ToolTipText = "Driver errors, late calls, missed routes, queue drops and errors in the opposite direction.";
            //
            // colRingMs
            //
            this.colRingMs.HeaderText = "Ring ms";
            this.colRingMs.Name = "colRingMs";
            this.colRingMs.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colRingMs.ToolTipText = "Average time in the fullest audio buffer for this direction, excluding driver and routing queues.";
            //
            // colDriverMs
            //
            this.colDriverMs.HeaderText = "Driver ms";
            this.colDriverMs.Name = "colDriverMs";
            this.colDriverMs.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colDriverMs.ToolTipText = "Delay reported by the driver. It can differ from the number you requested.";
            //
            // colTotalMs
            //
            this.colTotalMs.HeaderText = "Total ms";
            this.colTotalMs.Name = "colTotalMs";
            this.colTotalMs.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTotalMs.ToolTipText = "Driver delay plus the average of the longest ring and queue path in this direction.";
            //
            // colSwingPpm
            //
            this.colSwingPpm.HeaderText = "Swing ppm";
            this.colSwingPpm.Name = "colSwingPpm";
            this.colSwingPpm.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colSwingPpm.ToolTipText = "Range of the estimated clock correction in parts per million. Smaller means steadier.";
            //
            // _progress
            //
            this._progress.Name = "_progress";
            this._progress.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // _status
            //
            this._status.Name = "_status";
            this._status.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // buttons
            //
            this.buttons.Name = "buttons";
            this.buttons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.buttons.Controls.Add(this._close);
            this.buttons.Controls.Add(this._apply);
            this.buttons.Controls.Add(this._start);
            this.buttons.Controls.Add(this._extended);
            //
            // _close
            //
            this._close.Name = "_close";
            this._close.AutoSize = true;
            this._close.Size = new System.Drawing.Size(75, 25);
            this._close.Text = "Close";
            this._close.UseVisualStyleBackColor = true;
            //
            // _apply
            //
            this._apply.Name = "_apply";
            this._apply.AutoSize = true;
            this._apply.Size = new System.Drawing.Size(75, 25);
            this._apply.Text = "Apply";
            this._apply.UseVisualStyleBackColor = true;
            //
            // _start
            //
            this._start.Name = "_start";
            this._start.AutoSize = true;
            this._start.Size = new System.Drawing.Size(75, 25);
            this._start.Text = "Auto optimise";
            this._start.UseVisualStyleBackColor = true;
            //
            // _extended
            //
            this._extended.Name = "_extended";
            this._extended.Text = "Long test (5 min or more)";
            this._extended.AutoSize = true;
            //
            // VacOptimiser
            //
            this.Name = "VacOptimiser";
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ClientSize = new System.Drawing.Size(730, 555);
            this.Text = "VAC presets and optimisation";
            this.CancelButton = this._close;
            this.Controls.Add(this.page);
            this.buttons.ResumeLayout(false);
            this.buttons.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._results)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._comparison)).EndInit();
            this.choices.ResumeLayout(false);
            this.choices.PerformLayout();
            this.page.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.ToolTip _help;
        private System.Windows.Forms.Timer _timer;
        private System.Windows.Forms.TableLayoutPanel page;
        private System.Windows.Forms.TableLayoutPanel choices;
        private System.Windows.Forms.Label lblDirection;
        private System.Windows.Forms.ComboBox _direction;
        private System.Windows.Forms.Label lblOptimise;
        private System.Windows.Forms.ComboBox _mode;
        private System.Windows.Forms.Label lblClockPreset;
        private System.Windows.Forms.ComboBox _preset;
        private System.Windows.Forms.Label _hint;
        private System.Windows.Forms.DataGridView _comparison;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSetting;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCurrent;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProposed;
        private System.Windows.Forms.DataGridView _results;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTest;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStart;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnder;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOver;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOther;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRingMs;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDriverMs;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotalMs;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSwingPpm;
        private System.Windows.Forms.ProgressBar _progress;
        private System.Windows.Forms.Label _status;
        private System.Windows.Forms.FlowLayoutPanel buttons;
        private System.Windows.Forms.Button _close;
        private System.Windows.Forms.Button _apply;
        private System.Windows.Forms.Button _start;
        private System.Windows.Forms.CheckBox _extended;
    }
}
