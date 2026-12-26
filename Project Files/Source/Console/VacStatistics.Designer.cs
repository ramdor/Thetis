/*  VacStatistics.Designer.cs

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
    partial class VacStatistics
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.help = new System.Windows.Forms.ToolTip(this.components);
            this._timer = new System.Windows.Forms.Timer(this.components);
            this.table = new System.Windows.Forms.DataGridView();
            this.colSource = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnderflows = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOverflows = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQueueDrops = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRatio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFill = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCapacity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRingMs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQueueMs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPeakMs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBufferedMs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotalMs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.header = new System.Windows.Forms.TableLayoutPanel();
            this.lblDriverInput = new System.Windows.Forms.Label();
            this.lblDriverInputValue = new System.Windows.Forms.Label();
            this.lblDriverOutput = new System.Windows.Forms.Label();
            this.lblDriverOutputValue = new System.Windows.Forms.Label();
            this.lblCallbackCPU = new System.Windows.Forms.Label();
            this.lblCallbackCPUValue = new System.Windows.Forms.Label();
            this.lblMaxGap = new System.Windows.Forms.Label();
            this.lblMaxGapValue = new System.Windows.Forms.Label();
            this.lblLate = new System.Windows.Forms.Label();
            this.lblLateValue = new System.Windows.Forms.Label();
            this.lblDriverUnderflows = new System.Windows.Forms.Label();
            this.lblDriverUnderflowsValue = new System.Windows.Forms.Label();
            this.lblDriverOverflows = new System.Windows.Forms.Label();
            this.lblDriverOverflowsValue = new System.Windows.Forms.Label();
            this.lblRoutingReadMisses = new System.Windows.Forms.Label();
            this.lblRoutingReadMissesValue = new System.Windows.Forms.Label();
            this.lblRoutingWriteMisses = new System.Windows.Forms.Label();
            this.lblRoutingWriteMissesValue = new System.Windows.Forms.Label();
            this.lblStream = new System.Windows.Forms.Label();
            this.lblStreamValue = new System.Windows.Forms.Label();
            this.note = new System.Windows.Forms.Label();
            this.advice = new System.Windows.Forms.Label();
            this.reset_button = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.table)).BeginInit();
            this.header.SuspendLayout();
            this.SuspendLayout();
            //
            // help
            //
            this.help.AutoPopDelay = 15000;
            //
            // _timer
            //
            this._timer.Interval = 500;
            //
            // table
            //
            this.table.Name = "table";
            this.table.AllowUserToAddRows = false;
            this.table.AllowUserToDeleteRows = false;
            this.table.AllowUserToResizeRows = false;
            this.table.BackgroundColor = System.Drawing.SystemColors.Window;
            this.table.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.table.Dock = System.Windows.Forms.DockStyle.Fill;
            this.table.RowHeadersVisible = false;
            this.table.ReadOnly = true;
            this.table.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colSource,
                this.colUnderflows,
                this.colOverflows,
                this.colQueueDrops,
                this.colRatio,
                this.colFill,
                this.colCapacity,
                this.colRingMs,
                this.colQueueMs,
                this.colPeakMs,
                this.colBufferedMs,
                this.colTotalMs });
            //
            // colSource
            //
            this.colSource.HeaderText = "Source";
            this.colSource.Name = "colSource";
            this.colSource.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colSource.ToolTipText = "Where the reading comes from. A + joins two sources that share one set of readings.";
            //
            // colUnderflows
            //
            this.colUnderflows.HeaderText = "Underflows";
            this.colUnderflows.Name = "colUnderflows";
            this.colUnderflows.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colUnderflows.ToolTipText = "How often there was too little audio ready in time. Hover over a number to see where it happened.";
            //
            // colOverflows
            //
            this.colOverflows.HeaderText = "Overflows";
            this.colOverflows.Name = "colOverflows";
            this.colOverflows.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colOverflows.ToolTipText = "How often audio could not be accepted in time. Hover over a number to see where it happened.";
            //
            // colQueueDrops
            //
            this.colQueueDrops.HeaderText = "Queue drops";
            this.colQueueDrops.Name = "colQueueDrops";
            this.colQueueDrops.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colQueueDrops.ToolTipText = "Blocks of audio lost because the queue was full or skipped to catch up with playback.\nThese are counted separately from overflows.";
            //
            // colRatio
            //
            this.colRatio.HeaderText = "Ratio";
            this.colRatio.Name = "colRatio";
            this.colRatio.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colRatio.ToolTipText = "Estimated speed adjustment to keep the two audio clocks in step.\nSmall changes around 1.0000000 are normal. A forced setting can differ from this estimate.";
            //
            // colFill
            //
            this.colFill.HeaderText = "Fill";
            this.colFill.Name = "colFill";
            this.colFill.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colFill.ToolTipText = "How many audio frames are in the ring buffer now. Each frame holds one sample per channel.\nThe automatic adjustment aims for about half full.";
            //
            // colCapacity
            //
            this.colCapacity.HeaderText = "Capacity";
            this.colCapacity.Name = "colCapacity";
            this.colCapacity.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colCapacity.ToolTipText = "How many audio frames the ring buffer can hold when full. Compare this with Fill.";
            //
            // colRingMs
            //
            this.colRingMs.HeaderText = "Ring ms";
            this.colRingMs.Name = "colRingMs";
            this.colRingMs.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colRingMs.ToolTipText = "How many milliseconds of audio are in the ring buffer now. This is Fill shown as time.";
            //
            // colQueueMs
            //
            this.colQueueMs.HeaderText = "Queue ms";
            this.colQueueMs.Name = "colQueueMs";
            this.colQueueMs.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colQueueMs.ToolTipText = "Milliseconds of audio waiting to enter the ring buffer.\nA dash can appear briefly while audio is moving.";
            //
            // colPeakMs
            //
            this.colPeakMs.HeaderText = "Peak ms";
            this.colPeakMs.Name = "colPeakMs";
            this.colPeakMs.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colPeakMs.ToolTipText = "The most audio that has waited in the queue at once, in milliseconds, since the stream opened or you reset the counters.";
            //
            // colBufferedMs
            //
            this.colBufferedMs.HeaderText = "Buffered ms";
            this.colBufferedMs.Name = "colBufferedMs";
            this.colBufferedMs.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colBufferedMs.ToolTipText = "Estimated time in the ring buffer and queue together, in milliseconds.\nThis excludes the driver, radio and filters. A dash means the estimate is unavailable.";
            //
            // colTotalMs
            //
            this.colTotalMs.HeaderText = "Total ms";
            this.colTotalMs.Name = "colTotalMs";
            this.colTotalMs.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTotalMs.ToolTipText = "Estimated delay through this VAC in one direction. Adds the driver delay to Buffered ms.\nExcludes the radio, filters and other programs. A dash means a reading is unavailable.";
            //
            // header
            //
            this.header.Name = "header";
            this.header.ColumnCount = 5;
            this.header.Dock = System.Windows.Forms.DockStyle.Top;
            this.header.Size = new System.Drawing.Size(1060, 97);
            this.header.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.header.RowCount = 5;
            this.header.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.header.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.header.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.header.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.header.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.header.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 1F));
            this.header.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 1F));
            this.header.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 1F));
            this.header.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 1F));
            this.header.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 1F));
            this.header.Controls.Add(this.lblDriverInput, 0, 0);
            this.header.Controls.Add(this.lblDriverInputValue, 0, 1);
            this.header.Controls.Add(this.lblDriverOutput, 1, 0);
            this.header.Controls.Add(this.lblDriverOutputValue, 1, 1);
            this.header.Controls.Add(this.lblCallbackCPU, 2, 0);
            this.header.Controls.Add(this.lblCallbackCPUValue, 2, 1);
            this.header.Controls.Add(this.lblMaxGap, 3, 0);
            this.header.Controls.Add(this.lblMaxGapValue, 3, 1);
            this.header.Controls.Add(this.lblLate, 4, 0);
            this.header.Controls.Add(this.lblLateValue, 4, 1);
            this.header.Controls.Add(this.lblDriverUnderflows, 0, 2);
            this.header.Controls.Add(this.lblDriverUnderflowsValue, 0, 3);
            this.header.Controls.Add(this.lblDriverOverflows, 1, 2);
            this.header.Controls.Add(this.lblDriverOverflowsValue, 1, 3);
            this.header.Controls.Add(this.lblRoutingReadMisses, 2, 2);
            this.header.Controls.Add(this.lblRoutingReadMissesValue, 2, 3);
            this.header.Controls.Add(this.lblRoutingWriteMisses, 3, 2);
            this.header.Controls.Add(this.lblRoutingWriteMissesValue, 3, 3);
            this.header.Controls.Add(this.lblStream, 4, 2);
            this.header.Controls.Add(this.lblStreamValue, 4, 3);
            this.header.Controls.Add(this.note, 0, 4);
            this.header.SetColumnSpan(this.note, 5);
            //
            // lblDriverInput
            //
            this.lblDriverInput.Name = "lblDriverInput";
            this.lblDriverInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDriverInput.Text = "Driver input";
            this.lblDriverInput.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblDriverInputValue
            //
            this.lblDriverInputValue.Name = "lblDriverInputValue";
            this.lblDriverInputValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDriverInputValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDriverInputValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            //
            // lblDriverOutput
            //
            this.lblDriverOutput.Name = "lblDriverOutput";
            this.lblDriverOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDriverOutput.Text = "Driver output";
            this.lblDriverOutput.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblDriverOutputValue
            //
            this.lblDriverOutputValue.Name = "lblDriverOutputValue";
            this.lblDriverOutputValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDriverOutputValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDriverOutputValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            //
            // lblCallbackCPU
            //
            this.lblCallbackCPU.Name = "lblCallbackCPU";
            this.lblCallbackCPU.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCallbackCPU.Text = "Callback CPU";
            this.lblCallbackCPU.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblCallbackCPUValue
            //
            this.lblCallbackCPUValue.Name = "lblCallbackCPUValue";
            this.lblCallbackCPUValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCallbackCPUValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCallbackCPUValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            //
            // lblMaxGap
            //
            this.lblMaxGap.Name = "lblMaxGap";
            this.lblMaxGap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMaxGap.Text = "Max gap";
            this.lblMaxGap.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblMaxGapValue
            //
            this.lblMaxGapValue.Name = "lblMaxGapValue";
            this.lblMaxGapValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMaxGapValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMaxGapValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            //
            // lblLate
            //
            this.lblLate.Name = "lblLate";
            this.lblLate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLate.Text = "Late";
            this.lblLate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblLateValue
            //
            this.lblLateValue.Name = "lblLateValue";
            this.lblLateValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLateValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLateValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            //
            // lblDriverUnderflows
            //
            this.lblDriverUnderflows.Name = "lblDriverUnderflows";
            this.lblDriverUnderflows.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDriverUnderflows.Text = "Driver underflows";
            this.lblDriverUnderflows.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblDriverUnderflowsValue
            //
            this.lblDriverUnderflowsValue.Name = "lblDriverUnderflowsValue";
            this.lblDriverUnderflowsValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDriverUnderflowsValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDriverUnderflowsValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            //
            // lblDriverOverflows
            //
            this.lblDriverOverflows.Name = "lblDriverOverflows";
            this.lblDriverOverflows.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDriverOverflows.Text = "Driver overflows";
            this.lblDriverOverflows.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblDriverOverflowsValue
            //
            this.lblDriverOverflowsValue.Name = "lblDriverOverflowsValue";
            this.lblDriverOverflowsValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDriverOverflowsValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDriverOverflowsValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            //
            // lblRoutingReadMisses
            //
            this.lblRoutingReadMisses.Name = "lblRoutingReadMisses";
            this.lblRoutingReadMisses.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRoutingReadMisses.Text = "Routing read misses";
            this.lblRoutingReadMisses.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblRoutingReadMissesValue
            //
            this.lblRoutingReadMissesValue.Name = "lblRoutingReadMissesValue";
            this.lblRoutingReadMissesValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRoutingReadMissesValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblRoutingReadMissesValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            //
            // lblRoutingWriteMisses
            //
            this.lblRoutingWriteMisses.Name = "lblRoutingWriteMisses";
            this.lblRoutingWriteMisses.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRoutingWriteMisses.Text = "Routing write misses";
            this.lblRoutingWriteMisses.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblRoutingWriteMissesValue
            //
            this.lblRoutingWriteMissesValue.Name = "lblRoutingWriteMissesValue";
            this.lblRoutingWriteMissesValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRoutingWriteMissesValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblRoutingWriteMissesValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            //
            // lblStream
            //
            this.lblStream.Name = "lblStream";
            this.lblStream.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStream.Text = "Stream";
            this.lblStream.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblStreamValue
            //
            this.lblStreamValue.Name = "lblStreamValue";
            this.lblStreamValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStreamValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblStreamValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            //
            // note
            //
            this.note.Name = "note";
            this.note.Dock = System.Windows.Forms.DockStyle.Fill;
            this.note.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // advice
            //
            this.advice.Name = "advice";
            this.advice.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.advice.Size = new System.Drawing.Size(1060, 47);
            this.advice.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.advice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // reset_button
            //
            this.reset_button.Name = "reset_button";
            this.reset_button.AutoSize = true;
            this.reset_button.Size = new System.Drawing.Size(1060, 25);
            this.reset_button.Text = "Reset counters";
            this.reset_button.UseVisualStyleBackColor = true;
            this.reset_button.Dock = System.Windows.Forms.DockStyle.Bottom;
            //
            // VacStatistics
            //
            this.Name = "VacStatistics";
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.ClientSize = new System.Drawing.Size(1060, 420);
            this.Text = "VAC statistics";
            this.Controls.Add(this.table);
            this.Controls.Add(this.header);
            this.Controls.Add(this.advice);
            this.Controls.Add(this.reset_button);
            this.header.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.table)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.ToolTip help;
        private System.Windows.Forms.Timer _timer;
        private System.Windows.Forms.DataGridView table;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnderflows;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOverflows;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQueueDrops;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRatio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFill;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCapacity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRingMs;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQueueMs;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPeakMs;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBufferedMs;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotalMs;
        private System.Windows.Forms.TableLayoutPanel header;
        private System.Windows.Forms.Label lblDriverInput;
        private System.Windows.Forms.Label lblDriverInputValue;
        private System.Windows.Forms.Label lblDriverOutput;
        private System.Windows.Forms.Label lblDriverOutputValue;
        private System.Windows.Forms.Label lblCallbackCPU;
        private System.Windows.Forms.Label lblCallbackCPUValue;
        private System.Windows.Forms.Label lblMaxGap;
        private System.Windows.Forms.Label lblMaxGapValue;
        private System.Windows.Forms.Label lblLate;
        private System.Windows.Forms.Label lblLateValue;
        private System.Windows.Forms.Label lblDriverUnderflows;
        private System.Windows.Forms.Label lblDriverUnderflowsValue;
        private System.Windows.Forms.Label lblDriverOverflows;
        private System.Windows.Forms.Label lblDriverOverflowsValue;
        private System.Windows.Forms.Label lblRoutingReadMisses;
        private System.Windows.Forms.Label lblRoutingReadMissesValue;
        private System.Windows.Forms.Label lblRoutingWriteMisses;
        private System.Windows.Forms.Label lblRoutingWriteMissesValue;
        private System.Windows.Forms.Label lblStream;
        private System.Windows.Forms.Label lblStreamValue;
        private System.Windows.Forms.Label note;
        private System.Windows.Forms.Label advice;
        private System.Windows.Forms.Button reset_button;
    }
}
