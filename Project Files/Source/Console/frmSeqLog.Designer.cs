/*  frmSeqLog.Designer.cs

This file is part of a program that implements a Software-Defined Radio.

This code/file can be found on GitHub : https://github.com/ramdor/Thetis

Copyright (C) 2020-2026 Richard Samphire MW0LGE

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
// MW0LGE(ai) Licence header

namespace Thetis
{
    partial class frmSeqLog
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.txtLog = new System.Windows.Forms.TextBoxTS();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.groupDumpCap = new System.Windows.Forms.GroupBoxTS();
            this.labelTS9 = new System.Windows.Forms.LabelTS();
            this.btnShowDumpCapFolder = new System.Windows.Forms.ButtonTS();
            this.chkClearRingBufferFolderOnRestart = new System.Windows.Forms.CheckBoxTS();
            this.chkKillOnNegativeOnly = new System.Windows.Forms.CheckBoxTS();
            this.labelTS8 = new System.Windows.Forms.LabelTS();
            this.udInterface = new System.Windows.Forms.NumericUpDownTS();
            this.chkDumpCapEnabled = new System.Windows.Forms.CheckBoxTS();
            this.labelTS7 = new System.Windows.Forms.LabelTS();
            this.btnSetWireSharkFolder = new System.Windows.Forms.ButtonTS();
            this.txtWireSharkFolder = new System.Windows.Forms.TextBoxTS();
            this.panelTS3 = new System.Windows.Forms.PanelTS();
            this.chkStatusBarWarningNegativeOnly = new System.Windows.Forms.CheckBoxTS();
            this.labelTS1 = new System.Windows.Forms.LabelTS();
            this.labelTS2 = new System.Windows.Forms.LabelTS();
            this.panelTS2 = new System.Windows.Forms.PanelTS();
            this.labelTS3 = new System.Windows.Forms.LabelTS();
            this.panelTS1 = new System.Windows.Forms.PanelTS();
            this.labelTS4 = new System.Windows.Forms.LabelTS();
            this.btnCopyImageToClipboard = new System.Windows.Forms.ButtonTS();
            this.labelTS5 = new System.Windows.Forms.LabelTS();
            this.btnCopyToClipboard = new System.Windows.Forms.ButtonTS();
            this.btnClear = new System.Windows.Forms.ButtonTS();
            this.tabMain.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.groupDumpCap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udInterface)).BeginInit();
            this.panelTS3.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tabPage1);
            this.tabMain.Controls.Add(this.tabPage2);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Location = new System.Drawing.Point(0, 168);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(852, 546);
            this.tabMain.TabIndex = 12;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.SystemColors.Control;
            this.tabPage1.Controls.Add(this.txtLog);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(844, 520);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "SEQ Errors";
            // 
            // txtLog
            // 
            this.txtLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLog.Font = new System.Drawing.Font("Courier New", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLog.Location = new System.Drawing.Point(3, 3);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtLog.Size = new System.Drawing.Size(838, 514);
            this.txtLog.TabIndex = 1;
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.SystemColors.Control;
            this.tabPage2.Controls.Add(this.groupDumpCap);
            this.tabPage2.Controls.Add(this.labelTS7);
            this.tabPage2.Controls.Add(this.btnSetWireSharkFolder);
            this.tabPage2.Controls.Add(this.txtWireSharkFolder);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(844, 520);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "WireShark / DumpCap";
            // 
            // groupDumpCap
            // 
            this.groupDumpCap.Controls.Add(this.labelTS9);
            this.groupDumpCap.Controls.Add(this.btnShowDumpCapFolder);
            this.groupDumpCap.Controls.Add(this.chkClearRingBufferFolderOnRestart);
            this.groupDumpCap.Controls.Add(this.chkKillOnNegativeOnly);
            this.groupDumpCap.Controls.Add(this.labelTS8);
            this.groupDumpCap.Controls.Add(this.udInterface);
            this.groupDumpCap.Controls.Add(this.chkDumpCapEnabled);
            this.groupDumpCap.Location = new System.Drawing.Point(30, 85);
            this.groupDumpCap.Name = "groupDumpCap";
            this.groupDumpCap.Size = new System.Drawing.Size(539, 218);
            this.groupDumpCap.TabIndex = 3;
            this.groupDumpCap.TabStop = false;
            this.groupDumpCap.Text = "DumpCap [xxxxxxxxx]";
            // 
            // labelTS9
            // 
            this.labelTS9.Image = null;
            this.labelTS9.Location = new System.Drawing.Point(295, 29);
            this.labelTS9.Name = "labelTS9";
            this.labelTS9.Size = new System.Drawing.Size(239, 38);
            this.labelTS9.TabIndex = 6;
            this.labelTS9.Text = "obtained by running DumpCap.exe -D on command line and using number on left of li" +
    "st";
            // 
            // btnShowDumpCapFolder
            // 
            this.btnShowDumpCapFolder.Image = null;
            this.btnShowDumpCapFolder.Location = new System.Drawing.Point(22, 144);
            this.btnShowDumpCapFolder.Name = "btnShowDumpCapFolder";
            this.btnShowDumpCapFolder.Size = new System.Drawing.Size(147, 50);
            this.btnShowDumpCapFolder.TabIndex = 5;
            this.btnShowDumpCapFolder.Text = "Open DumpCap Folder";
            this.btnShowDumpCapFolder.UseVisualStyleBackColor = true;
            this.btnShowDumpCapFolder.Click += new System.EventHandler(this.btnShowDumpCapFolder_Click);
            // 
            // chkClearRingBufferFolderOnRestart
            // 
            this.chkClearRingBufferFolderOnRestart.AutoSize = true;
            this.chkClearRingBufferFolderOnRestart.Image = null;
            this.chkClearRingBufferFolderOnRestart.Location = new System.Drawing.Point(21, 108);
            this.chkClearRingBufferFolderOnRestart.Name = "chkClearRingBufferFolderOnRestart";
            this.chkClearRingBufferFolderOnRestart.Size = new System.Drawing.Size(211, 17);
            this.chkClearRingBufferFolderOnRestart.TabIndex = 4;
            this.chkClearRingBufferFolderOnRestart.Text = "Clear DumpCap folder on Thetis startup";
            this.chkClearRingBufferFolderOnRestart.UseVisualStyleBackColor = true;
            this.chkClearRingBufferFolderOnRestart.CheckedChanged += new System.EventHandler(this.chkClearRingBufferFolderOnRestart_CheckedChanged);
            // 
            // chkKillOnNegativeOnly
            // 
            this.chkKillOnNegativeOnly.AutoSize = true;
            this.chkKillOnNegativeOnly.Image = null;
            this.chkKillOnNegativeOnly.Location = new System.Drawing.Point(21, 72);
            this.chkKillOnNegativeOnly.Name = "chkKillOnNegativeOnly";
            this.chkKillOnNegativeOnly.Size = new System.Drawing.Size(202, 17);
            this.chkKillOnNegativeOnly.TabIndex = 3;
            this.chkKillOnNegativeOnly.Text = "New ringbuffer files for -ve deltas only";
            this.chkKillOnNegativeOnly.UseVisualStyleBackColor = true;
            this.chkKillOnNegativeOnly.CheckedChanged += new System.EventHandler(this.chkKillOnNegativeOnly_CheckedChanged);
            // 
            // labelTS8
            // 
            this.labelTS8.AutoSize = true;
            this.labelTS8.Image = null;
            this.labelTS8.Location = new System.Drawing.Point(198, 34);
            this.labelTS8.Name = "labelTS8";
            this.labelTS8.Size = new System.Drawing.Size(87, 13);
            this.labelTS8.TabIndex = 2;
            this.labelTS8.Text = "Interface number";
            this.labelTS8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // udInterface
            // 
            this.udInterface.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udInterface.Location = new System.Drawing.Point(154, 31);
            this.udInterface.Maximum = new decimal(new int[] {
            32,
            0,
            0,
            0});
            this.udInterface.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udInterface.Name = "udInterface";
            this.udInterface.Size = new System.Drawing.Size(38, 20);
            this.udInterface.TabIndex = 1;
            this.udInterface.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udInterface.ValueChanged += new System.EventHandler(this.udInterface_ValueChanged);
            // 
            // chkDumpCapEnabled
            // 
            this.chkDumpCapEnabled.AutoSize = true;
            this.chkDumpCapEnabled.Image = null;
            this.chkDumpCapEnabled.Location = new System.Drawing.Point(22, 34);
            this.chkDumpCapEnabled.Name = "chkDumpCapEnabled";
            this.chkDumpCapEnabled.Size = new System.Drawing.Size(65, 17);
            this.chkDumpCapEnabled.TabIndex = 0;
            this.chkDumpCapEnabled.Text = "Enabled";
            this.chkDumpCapEnabled.UseVisualStyleBackColor = true;
            this.chkDumpCapEnabled.CheckedChanged += new System.EventHandler(this.chkDumpCapEnabled_CheckedChanged);
            // 
            // labelTS7
            // 
            this.labelTS7.AutoSize = true;
            this.labelTS7.Image = null;
            this.labelTS7.Location = new System.Drawing.Point(25, 37);
            this.labelTS7.Name = "labelTS7";
            this.labelTS7.Size = new System.Drawing.Size(92, 13);
            this.labelTS7.TabIndex = 2;
            this.labelTS7.Text = "WireShark folder :";
            this.labelTS7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnSetWireSharkFolder
            // 
            this.btnSetWireSharkFolder.Image = null;
            this.btnSetWireSharkFolder.Location = new System.Drawing.Point(531, 26);
            this.btnSetWireSharkFolder.Name = "btnSetWireSharkFolder";
            this.btnSetWireSharkFolder.Size = new System.Drawing.Size(102, 34);
            this.btnSetWireSharkFolder.TabIndex = 1;
            this.btnSetWireSharkFolder.Text = "Select Folder";
            this.btnSetWireSharkFolder.UseVisualStyleBackColor = true;
            this.btnSetWireSharkFolder.Click += new System.EventHandler(this.btnSetWireSharkFolder_Click);
            // 
            // txtWireSharkFolder
            // 
            this.txtWireSharkFolder.Location = new System.Drawing.Point(123, 34);
            this.txtWireSharkFolder.Name = "txtWireSharkFolder";
            this.txtWireSharkFolder.ReadOnly = true;
            this.txtWireSharkFolder.Size = new System.Drawing.Size(401, 20);
            this.txtWireSharkFolder.TabIndex = 0;
            // 
            // panelTS3
            // 
            this.panelTS3.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.panelTS3.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.panelTS3.Controls.Add(this.chkStatusBarWarningNegativeOnly);
            this.panelTS3.Controls.Add(this.labelTS1);
            this.panelTS3.Controls.Add(this.labelTS2);
            this.panelTS3.Controls.Add(this.panelTS2);
            this.panelTS3.Controls.Add(this.labelTS3);
            this.panelTS3.Controls.Add(this.panelTS1);
            this.panelTS3.Controls.Add(this.labelTS4);
            this.panelTS3.Controls.Add(this.btnCopyImageToClipboard);
            this.panelTS3.Controls.Add(this.labelTS5);
            this.panelTS3.Controls.Add(this.btnCopyToClipboard);
            this.panelTS3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTS3.Location = new System.Drawing.Point(0, 0);
            this.panelTS3.Name = "panelTS3";
            this.panelTS3.Size = new System.Drawing.Size(852, 168);
            this.panelTS3.TabIndex = 13;
            // 
            // chkStatusBarWarningNegativeOnly
            // 
            this.chkStatusBarWarningNegativeOnly.AutoSize = true;
            this.chkStatusBarWarningNegativeOnly.Checked = true;
            this.chkStatusBarWarningNegativeOnly.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkStatusBarWarningNegativeOnly.Image = null;
            this.chkStatusBarWarningNegativeOnly.Location = new System.Drawing.Point(587, 140);
            this.chkStatusBarWarningNegativeOnly.Name = "chkStatusBarWarningNegativeOnly";
            this.chkStatusBarWarningNegativeOnly.Size = new System.Drawing.Size(171, 17);
            this.chkStatusBarWarningNegativeOnly.TabIndex = 12;
            this.chkStatusBarWarningNegativeOnly.Text = "Status bar warning on -VE only";
            this.chkStatusBarWarningNegativeOnly.UseVisualStyleBackColor = true;
            this.chkStatusBarWarningNegativeOnly.CheckedChanged += new System.EventHandler(this.chkStatusBarWarningNegativeOnly_CheckedChanged);
            // 
            // labelTS1
            // 
            this.labelTS1.AutoSize = true;
            this.labelTS1.Image = null;
            this.labelTS1.Location = new System.Drawing.Point(16, 20);
            this.labelTS1.Name = "labelTS1";
            this.labelTS1.Size = new System.Drawing.Size(621, 13);
            this.labelTS1.TabIndex = 2;
            this.labelTS1.Text = "This log shows inbound (radio->pc) UDP packet sequence errors. The numbers are a " +
    "delta from the next expected packet number.";
            // 
            // labelTS2
            // 
            this.labelTS2.AutoSize = true;
            this.labelTS2.Image = null;
            this.labelTS2.Location = new System.Drawing.Point(59, 67);
            this.labelTS2.Name = "labelTS2";
            this.labelTS2.Size = new System.Drawing.Size(281, 13);
            this.labelTS2.TabIndex = 3;
            this.labelTS2.Text = "0 = there is no delta so expected packet number is correct";
            // 
            // panelTS2
            // 
            this.panelTS2.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.panelTS2.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.panelTS2.BackgroundImage = global::Thetis.Properties.Resources.warning4;
            this.panelTS2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.panelTS2.Location = new System.Drawing.Point(35, 124);
            this.panelTS2.Name = "panelTS2";
            this.panelTS2.Size = new System.Drawing.Size(18, 16);
            this.panelTS2.TabIndex = 11;
            // 
            // labelTS3
            // 
            this.labelTS3.AutoSize = true;
            this.labelTS3.Image = null;
            this.labelTS3.Location = new System.Drawing.Point(59, 95);
            this.labelTS3.Name = "labelTS3";
            this.labelTS3.Size = new System.Drawing.Size(398, 13);
            this.labelTS3.TabIndex = 4;
            this.labelTS3.Text = "-ve = the packet arriving is older, and has a sequence number lower than expected" +
    "";
            // 
            // panelTS1
            // 
            this.panelTS1.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.panelTS1.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.panelTS1.BackColor = System.Drawing.Color.Red;
            this.panelTS1.BackgroundImage = global::Thetis.Properties.Resources.warning4;
            this.panelTS1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.panelTS1.Location = new System.Drawing.Point(35, 95);
            this.panelTS1.Name = "panelTS1";
            this.panelTS1.Size = new System.Drawing.Size(18, 16);
            this.panelTS1.TabIndex = 10;
            // 
            // labelTS4
            // 
            this.labelTS4.AutoSize = true;
            this.labelTS4.Image = null;
            this.labelTS4.Location = new System.Drawing.Point(59, 127);
            this.labelTS4.Name = "labelTS4";
            this.labelTS4.Size = new System.Drawing.Size(388, 13);
            this.labelTS4.TabIndex = 5;
            this.labelTS4.Text = "+ve = the packet arriving is greater than expected. This is likely to be packet l" +
    "oss";
            // 
            // btnCopyImageToClipboard
            // 
            this.btnCopyImageToClipboard.Enabled = false;
            this.btnCopyImageToClipboard.Image = null;
            this.btnCopyImageToClipboard.Location = new System.Drawing.Point(587, 61);
            this.btnCopyImageToClipboard.Name = "btnCopyImageToClipboard";
            this.btnCopyImageToClipboard.Size = new System.Drawing.Size(97, 61);
            this.btnCopyImageToClipboard.TabIndex = 9;
            this.btnCopyImageToClipboard.Text = "Copy Image To Clipboard";
            this.btnCopyImageToClipboard.UseVisualStyleBackColor = true;
            this.btnCopyImageToClipboard.Click += new System.EventHandler(this.btnCopyImageToClipboard_Click);
            // 
            // labelTS5
            // 
            this.labelTS5.AutoSize = true;
            this.labelTS5.Image = null;
            this.labelTS5.Location = new System.Drawing.Point(16, 37);
            this.labelTS5.Name = "labelTS5";
            this.labelTS5.Size = new System.Drawing.Size(343, 13);
            this.labelTS5.TabIndex = 6;
            this.labelTS5.Text = "A snapshot is taken when a sequence error is detected. s0 is the latest.";
            // 
            // btnCopyToClipboard
            // 
            this.btnCopyToClipboard.Enabled = false;
            this.btnCopyToClipboard.Image = null;
            this.btnCopyToClipboard.Location = new System.Drawing.Point(690, 61);
            this.btnCopyToClipboard.Name = "btnCopyToClipboard";
            this.btnCopyToClipboard.Size = new System.Drawing.Size(97, 61);
            this.btnCopyToClipboard.TabIndex = 8;
            this.btnCopyToClipboard.Text = "Copy Text To Clipboard";
            this.btnCopyToClipboard.UseVisualStyleBackColor = true;
            this.btnCopyToClipboard.Click += new System.EventHandler(this.btnCopyToClipboard_Click);
            // 
            // btnClear
            // 
            this.btnClear.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnClear.Image = null;
            this.btnClear.Location = new System.Drawing.Point(0, 714);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(852, 31);
            this.btnClear.TabIndex = 0;
            this.btnClear.Text = "HOLDER";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // frmSeqLog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(852, 745);
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.panelTS3);
            this.Controls.Add(this.btnClear);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.MinimumSize = new System.Drawing.Size(868, 784);
            this.Name = "frmSeqLog";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "SEQ Log";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmSeqLog_FormClosing);
            this.tabMain.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.groupDumpCap.ResumeLayout(false);
            this.groupDumpCap.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.udInterface)).EndInit();
            this.panelTS3.ResumeLayout(false);
            this.panelTS3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ButtonTS btnClear;
        private System.Windows.Forms.LabelTS labelTS1;
        private System.Windows.Forms.LabelTS labelTS2;
        private System.Windows.Forms.LabelTS labelTS3;
        private System.Windows.Forms.LabelTS labelTS4;
        private System.Windows.Forms.LabelTS labelTS5;
        private System.Windows.Forms.ButtonTS btnCopyToClipboard;
        private System.Windows.Forms.ButtonTS btnCopyImageToClipboard;
        private System.Windows.Forms.PanelTS panelTS1;
        private System.Windows.Forms.PanelTS panelTS2;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TextBoxTS txtLog;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.GroupBoxTS groupDumpCap;
        private System.Windows.Forms.CheckBoxTS chkKillOnNegativeOnly;
        private System.Windows.Forms.LabelTS labelTS8;
        private System.Windows.Forms.NumericUpDownTS udInterface;
        private System.Windows.Forms.CheckBoxTS chkDumpCapEnabled;
        private System.Windows.Forms.LabelTS labelTS7;
        private System.Windows.Forms.ButtonTS btnSetWireSharkFolder;
        private System.Windows.Forms.TextBoxTS txtWireSharkFolder;
        private System.Windows.Forms.CheckBoxTS chkClearRingBufferFolderOnRestart;
        private System.Windows.Forms.PanelTS panelTS3;
        private System.Windows.Forms.ButtonTS btnShowDumpCapFolder;
        private System.Windows.Forms.LabelTS labelTS9;
        private System.Windows.Forms.CheckBoxTS chkStatusBarWarningNegativeOnly;
    }
}