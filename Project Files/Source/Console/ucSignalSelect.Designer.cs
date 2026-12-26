/*  ucSignalSelect.Designer.cs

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
    partial class ucSignalSelect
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucSignalSelect));
            this.radSig = new System.Windows.Forms.RadioButtonTS();
            this.radSigAvg = new System.Windows.Forms.RadioButtonTS();
            this.radSigMaxBin = new System.Windows.Forms.RadioButtonTS();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.SuspendLayout();
            // 
            // radSig
            // 
            this.radSig.AutoSize = true;
            this.radSig.Image = null;
            this.radSig.Location = new System.Drawing.Point(3, 3);
            this.radSig.Name = "radSig";
            this.radSig.Size = new System.Drawing.Size(40, 17);
            this.radSig.TabIndex = 0;
            this.radSig.TabStop = true;
            this.radSig.Text = "Sig";
            this.toolTip1.SetToolTip(this.radSig, "Signal Peak");
            this.radSig.UseVisualStyleBackColor = true;
            this.radSig.CheckedChanged += new System.EventHandler(this.radSig_CheckedChanged);
            // 
            // radSigAvg
            // 
            this.radSigAvg.AutoSize = true;
            this.radSigAvg.Image = null;
            this.radSigAvg.Location = new System.Drawing.Point(49, 3);
            this.radSigAvg.Name = "radSigAvg";
            this.radSigAvg.Size = new System.Drawing.Size(44, 17);
            this.radSigAvg.TabIndex = 1;
            this.radSigAvg.TabStop = true;
            this.radSigAvg.Text = "Avg";
            this.toolTip1.SetToolTip(this.radSigAvg, "Signal Average");
            this.radSigAvg.UseVisualStyleBackColor = true;
            this.radSigAvg.CheckedChanged += new System.EventHandler(this.radSigAvg_CheckedChanged);
            // 
            // radSigMaxBin
            // 
            this.radSigMaxBin.AutoSize = true;
            this.radSigMaxBin.Image = null;
            this.radSigMaxBin.Location = new System.Drawing.Point(99, 3);
            this.radSigMaxBin.Name = "radSigMaxBin";
            this.radSigMaxBin.Size = new System.Drawing.Size(63, 17);
            this.radSigMaxBin.TabIndex = 2;
            this.radSigMaxBin.TabStop = true;
            this.radSigMaxBin.Text = "Max Bin";
            this.toolTip1.SetToolTip(this.radSigMaxBin, resources.GetString("radSigMaxBin.ToolTip"));
            this.radSigMaxBin.UseVisualStyleBackColor = true;
            this.radSigMaxBin.CheckedChanged += new System.EventHandler(this.radSigMaxBin_CheckedChanged);
            // 
            // ucSignalSelect
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.radSigMaxBin);
            this.Controls.Add(this.radSigAvg);
            this.Controls.Add(this.radSig);
            this.Name = "ucSignalSelect";
            this.Size = new System.Drawing.Size(162, 24);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButtonTS radSig;
        private System.Windows.Forms.RadioButtonTS radSigAvg;
        private System.Windows.Forms.RadioButtonTS radSigMaxBin;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
