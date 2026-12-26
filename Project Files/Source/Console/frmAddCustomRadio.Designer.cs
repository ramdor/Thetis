/*  frmAddCustomRadio.Designer.cs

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
    partial class frmAddCustomRadio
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAddCustomRadio));
            this.labelTS1 = new System.Windows.Forms.LabelTS();
            this.btnCancel = new System.Windows.Forms.ButtonTS();
            this.btnOK = new System.Windows.Forms.ButtonTS();
            this.labelTS2 = new System.Windows.Forms.LabelTS();
            this.comboNICS = new System.Windows.Forms.ComboBoxTS();
            this.txtSpecificRadio = new System.Windows.Forms.TextBoxTS();
            this.labelTS3 = new System.Windows.Forms.LabelTS();
            this.comboProtocol = new System.Windows.Forms.ComboBoxTS();
            this.labelTS4 = new System.Windows.Forms.LabelTS();
            this.labelTS5 = new System.Windows.Forms.LabelTS();
            this.txtBoard = new System.Windows.Forms.TextBoxTS();
            this.SuspendLayout();
            // 
            // labelTS1
            // 
            this.labelTS1.AutoSize = true;
            this.labelTS1.Font = new System.Drawing.Font("Courier New", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTS1.Image = null;
            this.labelTS1.Location = new System.Drawing.Point(12, 9);
            this.labelTS1.Name = "labelTS1";
            this.labelTS1.Size = new System.Drawing.Size(463, 240);
            this.labelTS1.TabIndex = 0;
            this.labelTS1.Text = resources.GetString("labelTS1.Text");
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Image = null;
            this.btnCancel.Location = new System.Drawing.Point(408, 358);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Selectable = true;
            this.btnCancel.Size = new System.Drawing.Size(86, 27);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnOK
            // 
            this.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOK.Image = null;
            this.btnOK.Location = new System.Drawing.Point(316, 358);
            this.btnOK.Name = "btnOK";
            this.btnOK.Selectable = true;
            this.btnOK.Size = new System.Drawing.Size(86, 27);
            this.btnOK.TabIndex = 2;
            this.btnOK.Text = "Add";
            this.btnOK.UseVisualStyleBackColor = true;
            // 
            // labelTS2
            // 
            this.labelTS2.AutoSize = true;
            this.labelTS2.Image = null;
            this.labelTS2.Location = new System.Drawing.Point(34, 268);
            this.labelTS2.Name = "labelTS2";
            this.labelTS2.Size = new System.Drawing.Size(46, 13);
            this.labelTS2.TabIndex = 3;
            this.labelTS2.Text = "Via NIC:";
            // 
            // comboNICS
            // 
            this.comboNICS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboNICS.FormattingEnabled = true;
            this.comboNICS.Location = new System.Drawing.Point(86, 265);
            this.comboNICS.Name = "comboNICS";
            this.comboNICS.Size = new System.Drawing.Size(408, 21);
            this.comboNICS.TabIndex = 129;
            // 
            // txtSpecificRadio
            // 
            this.txtSpecificRadio.Location = new System.Drawing.Point(86, 292);
            this.txtSpecificRadio.Name = "txtSpecificRadio";
            this.txtSpecificRadio.Size = new System.Drawing.Size(242, 20);
            this.txtSpecificRadio.TabIndex = 130;
            this.txtSpecificRadio.Text = "192.168.0.155:1024";
            // 
            // labelTS3
            // 
            this.labelTS3.AutoSize = true;
            this.labelTS3.Image = null;
            this.labelTS3.Location = new System.Drawing.Point(10, 295);
            this.labelTS3.Name = "labelTS3";
            this.labelTS3.Size = new System.Drawing.Size(70, 13);
            this.labelTS3.TabIndex = 131;
            this.labelTS3.Text = "Radio IP:Port";
            // 
            // comboProtocol
            // 
            this.comboProtocol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboProtocol.FormattingEnabled = true;
            this.comboProtocol.Items.AddRange(new object[] {
            "Protocol 1",
            "Protocol 2"});
            this.comboProtocol.Location = new System.Drawing.Point(86, 318);
            this.comboProtocol.Name = "comboProtocol";
            this.comboProtocol.Size = new System.Drawing.Size(150, 21);
            this.comboProtocol.TabIndex = 133;
            // 
            // labelTS4
            // 
            this.labelTS4.AutoSize = true;
            this.labelTS4.Image = null;
            this.labelTS4.Location = new System.Drawing.Point(31, 321);
            this.labelTS4.Name = "labelTS4";
            this.labelTS4.Size = new System.Drawing.Size(49, 13);
            this.labelTS4.TabIndex = 132;
            this.labelTS4.Text = "Protocol:";
            // 
            // labelTS5
            // 
            this.labelTS5.AutoSize = true;
            this.labelTS5.Image = null;
            this.labelTS5.Location = new System.Drawing.Point(42, 349);
            this.labelTS5.Name = "labelTS5";
            this.labelTS5.Size = new System.Drawing.Size(38, 13);
            this.labelTS5.TabIndex = 134;
            this.labelTS5.Text = "Board:";
            // 
            // txtBoard
            // 
            this.txtBoard.Location = new System.Drawing.Point(86, 345);
            this.txtBoard.Name = "txtBoard";
            this.txtBoard.ReadOnly = true;
            this.txtBoard.Size = new System.Drawing.Size(150, 20);
            this.txtBoard.TabIndex = 135;
            // 
            // frmAddCustomRadio
            // 
            this.AcceptButton = this.btnOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(506, 397);
            this.Controls.Add(this.txtBoard);
            this.Controls.Add(this.labelTS5);
            this.Controls.Add(this.comboProtocol);
            this.Controls.Add(this.labelTS4);
            this.Controls.Add(this.labelTS3);
            this.Controls.Add(this.txtSpecificRadio);
            this.Controls.Add(this.comboNICS);
            this.Controls.Add(this.labelTS2);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.labelTS1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAddCustomRadio";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add Custom Radio";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.LabelTS labelTS1;
        private System.Windows.Forms.ButtonTS btnCancel;
        private System.Windows.Forms.ButtonTS btnOK;
        private System.Windows.Forms.LabelTS labelTS2;
        private System.Windows.Forms.ComboBoxTS comboNICS;
        private System.Windows.Forms.TextBoxTS txtSpecificRadio;
        private System.Windows.Forms.LabelTS labelTS3;
        private System.Windows.Forms.ComboBoxTS comboProtocol;
        private System.Windows.Forms.LabelTS labelTS4;
        private System.Windows.Forms.LabelTS labelTS5;
        private System.Windows.Forms.TextBoxTS txtBoard;
    }
}