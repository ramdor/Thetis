/*  DiversityDetails.Designer.cs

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
    partial class DiversityDetails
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
            this.detailState = new System.Windows.Forms.Label();
            this.detailNames = new System.Windows.Forms.Label();
            this.detailValues = new System.Windows.Forms.Label();
            this.detailHint = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // detailState
            //
            this.detailState.Name = "detailState";
            this.detailState.Location = new System.Drawing.Point(0, 0);
            this.detailState.Size = new System.Drawing.Size(278, 26);
            this.detailState.Text = "Status";
            this.detailState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.detailState.UseMnemonic = false;
            //
            // detailNames
            //
            this.detailNames.Name = "detailNames";
            this.detailNames.Location = new System.Drawing.Point(10, 34);
            this.detailNames.Size = new System.Drawing.Size(160, 96);
            this.detailNames.Text = "Measurements";
            this.detailNames.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.detailNames.UseMnemonic = false;
            //
            // detailValues
            //
            this.detailValues.Name = "detailValues";
            this.detailValues.Location = new System.Drawing.Point(170, 34);
            this.detailValues.Size = new System.Drawing.Size(98, 96);
            this.detailValues.Text = "Values";
            this.detailValues.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.detailValues.UseMnemonic = false;
            //
            // detailHint
            //
            this.detailHint.Name = "detailHint";
            this.detailHint.Location = new System.Drawing.Point(10, 130);
            this.detailHint.Size = new System.Drawing.Size(258, 44);
            this.detailHint.Text = "Guidance";
            this.detailHint.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.detailHint.UseMnemonic = false;
            //
            // DiversityDetails
            //
            this.Name = "DiversityDetails";
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(278, 176);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Diversity details";
            this.Controls.Add(this.detailState);
            this.Controls.Add(this.detailNames);
            this.Controls.Add(this.detailValues);
            this.Controls.Add(this.detailHint);
            this.ResumeLayout(false);
        }

        #endregion

        internal System.Windows.Forms.Label detailState;
        internal System.Windows.Forms.Label detailNames;
        internal System.Windows.Forms.Label detailValues;
        internal System.Windows.Forms.Label detailHint;
    }
}
