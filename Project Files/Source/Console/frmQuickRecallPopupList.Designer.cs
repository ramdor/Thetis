/*  frmQuickRecallPopupList.Designer.cs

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
    partial class frmQuickRecallPopupList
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
            this.lstboxFrequencies = new Thetis.QuickRecallListBox();
            this.SuspendLayout();
            // 
            // lstboxFrequencies
            // 
            this.lstboxFrequencies.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lstboxFrequencies.BackColor = System.Drawing.SystemColors.ControlDark;
            this.lstboxFrequencies.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstboxFrequencies.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lstboxFrequencies.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstboxFrequencies.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lstboxFrequencies.FormattingEnabled = true;
            this.lstboxFrequencies.ItemHeight = 20;
            this.lstboxFrequencies.Location = new System.Drawing.Point(8, 5);
            this.lstboxFrequencies.Name = "lstboxFrequencies";
            this.lstboxFrequencies.Size = new System.Drawing.Size(105, 320);
            this.lstboxFrequencies.TabIndex = 0;
            this.lstboxFrequencies.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lstboxFrequencies_MouseClick);
            // 
            // frmQuickRecallPopupList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ClientSize = new System.Drawing.Size(120, 335);
            this.Controls.Add(this.lstboxFrequencies);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmQuickRecallPopupList";
            this.Text = "frmQuickRecallPopupList";
            this.ResumeLayout(false);

        }

        #endregion

        private QuickRecallListBox lstboxFrequencies;
    }
}