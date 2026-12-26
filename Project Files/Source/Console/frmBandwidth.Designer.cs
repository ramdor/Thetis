/*  frmBandwidth.Designer.cs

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
    partial class frmBandwidth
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
            this.components = new System.ComponentModel.Container();
            this.timerReadBandwidth = new System.Windows.Forms.Timer(this.components);
            this.radMbit = new System.Windows.Forms.RadioButtonTS();
            this.radKB = new System.Windows.Forms.RadioButtonTS();
            this.ucBandwidthView = new Thetis.ucBandwidthView();
            this.chkOnTop = new System.Windows.Forms.CheckBoxTS();
            this.SuspendLayout();
            // 
            // timerReadBandwidth
            // 
            this.timerReadBandwidth.Interval = 500;
            this.timerReadBandwidth.Tick += new System.EventHandler(this.timerReadBandwidth_Tick);
            // 
            // radMbit
            // 
            this.radMbit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.radMbit.AutoSize = true;
            this.radMbit.Checked = true;
            this.radMbit.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.radMbit.Image = null;
            this.radMbit.Location = new System.Drawing.Point(63, 139);
            this.radMbit.Name = "radMbit";
            this.radMbit.Size = new System.Drawing.Size(55, 17);
            this.radMbit.TabIndex = 2;
            this.radMbit.TabStop = true;
            this.radMbit.Text = "Mbit/s";
            this.radMbit.UseVisualStyleBackColor = true;
            this.radMbit.CheckedChanged += new System.EventHandler(this.radUnits_CheckedChanged);
            // 
            // radKB
            // 
            this.radKB.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.radKB.AutoSize = true;
            this.radKB.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.radKB.Image = null;
            this.radKB.Location = new System.Drawing.Point(9, 139);
            this.radKB.Name = "radKB";
            this.radKB.Size = new System.Drawing.Size(48, 17);
            this.radKB.TabIndex = 1;
            this.radKB.Text = "kB/s";
            this.radKB.UseVisualStyleBackColor = true;
            this.radKB.CheckedChanged += new System.EventHandler(this.radUnits_CheckedChanged);
            // 
            // ucBandwidthView
            // 
            this.ucBandwidthView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ucBandwidthView.BackColor = System.Drawing.Color.Black;
            this.ucBandwidthView.DisplayUnits = Thetis.ucBandwidthView.BandwidthUnits.Mbitps;
            this.ucBandwidthView.EnableSmoothing = false;
            this.ucBandwidthView.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.ucBandwidthView.ForeColor = System.Drawing.Color.White;
            this.ucBandwidthView.HistorySeconds = 60;
            this.ucBandwidthView.Location = new System.Drawing.Point(0, 6);
            this.ucBandwidthView.Name = "ucBandwidthView";
            this.ucBandwidthView.ShowGrid = true;
            this.ucBandwidthView.Size = new System.Drawing.Size(304, 127);
            this.ucBandwidthView.SmoothingFactor = 0.2D;
            this.ucBandwidthView.TabIndex = 0;
            // 
            // chkOnTop
            // 
            this.chkOnTop.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.chkOnTop.AutoSize = true;
            this.chkOnTop.BackColor = System.Drawing.Color.Transparent;
            this.chkOnTop.Checked = true;
            this.chkOnTop.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkOnTop.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.chkOnTop.Image = null;
            this.chkOnTop.Location = new System.Drawing.Point(230, 139);
            this.chkOnTop.Name = "chkOnTop";
            this.chkOnTop.Size = new System.Drawing.Size(62, 17);
            this.chkOnTop.TabIndex = 3;
            this.chkOnTop.Text = "On Top";
            this.chkOnTop.UseVisualStyleBackColor = false;
            this.chkOnTop.CheckedChanged += new System.EventHandler(this.chkOnTop_CheckedChanged);
            // 
            // frmBandwidth
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(304, 161);
            this.Controls.Add(this.chkOnTop);
            this.Controls.Add(this.radMbit);
            this.Controls.Add(this.radKB);
            this.Controls.Add(this.ucBandwidthView);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.MaximumSize = new System.Drawing.Size(640, 480);
            this.MinimumSize = new System.Drawing.Size(320, 200);
            this.Name = "frmBandwidth";
            this.Text = "Bandwidth";
            this.TopMost = true;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmBandwidth_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private ucBandwidthView ucBandwidthView;
        private System.Windows.Forms.RadioButtonTS radKB;
        private System.Windows.Forms.RadioButtonTS radMbit;
        private System.Windows.Forms.Timer timerReadBandwidth;
        private System.Windows.Forms.CheckBoxTS chkOnTop;
    }
}