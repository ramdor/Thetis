/*  WebClientSettings.Designer.cs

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
    partial class WebClientSettings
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
            this.tips = new System.Windows.Forms.ToolTip(this.components);
            this.lblBind = new System.Windows.Forms.LabelTS();
            this.bind = new System.Windows.Forms.TextBoxTS();
            this.picker = new System.Windows.Forms.ButtonTS();
            this.https = new System.Windows.Forms.CheckBoxTS();
            this.lblHost = new System.Windows.Forms.LabelTS();
            this.host = new System.Windows.Forms.TextBoxTS();
            this.startup = new System.Windows.Forms.CheckBoxTS();
            this.logging = new System.Windows.Forms.CheckBoxTS();
            this.info = new System.Windows.Forms.LabelTS();
            this.ok = new System.Windows.Forms.ButtonTS();
            this.cancel = new System.Windows.Forms.ButtonTS();
            this.SuspendLayout();
            //
            // tips
            //
            //
            // lblBind
            //
            this.lblBind.Name = "lblBind";
            this.lblBind.Location = new System.Drawing.Point(15, 17);
            this.lblBind.Size = new System.Drawing.Size(79, 13);
            this.lblBind.Text = "Bind IP and port";
            this.lblBind.TabIndex = 0;
            this.lblBind.AutoSize = true;
            //
            // bind
            //
            this.bind.Name = "bind";
            this.bind.Location = new System.Drawing.Point(138, 14);
            this.bind.Size = new System.Drawing.Size(186, 20);
            this.bind.TabIndex = 1;
            //
            // picker
            //
            this.picker.Name = "picker";
            this.picker.Location = new System.Drawing.Point(330, 12);
            this.picker.Size = new System.Drawing.Size(76, 23);
            this.picker.Text = "IPv4...";
            this.picker.TabIndex = 2;
            //
            // https
            //
            this.https.Name = "https";
            this.https.Location = new System.Drawing.Point(15, 48);
            this.https.Size = new System.Drawing.Size(184, 17);
            this.https.Text = "HTTPS using the TCI certificate";
            this.https.TabIndex = 3;
            this.https.AutoSize = true;
            //
            // lblHost
            //
            this.lblHost.Name = "lblHost";
            this.lblHost.Location = new System.Drawing.Point(15, 79);
            this.lblHost.Size = new System.Drawing.Size(76, 13);
            this.lblHost.Text = "Host (optional)";
            this.lblHost.TabIndex = 4;
            this.lblHost.AutoSize = true;
            //
            // host
            //
            this.host.Name = "host";
            this.host.Location = new System.Drawing.Point(138, 76);
            this.host.Size = new System.Drawing.Size(268, 20);
            this.host.TabIndex = 5;
            //
            // startup
            //
            this.startup.Name = "startup";
            this.startup.Location = new System.Drawing.Point(15, 110);
            this.startup.Size = new System.Drawing.Size(189, 17);
            this.startup.Text = "Start the web server with Thetis";
            this.startup.TabIndex = 6;
            this.startup.AutoSize = true;
            //
            // logging
            //
            this.logging.Name = "logging";
            this.logging.Location = new System.Drawing.Point(15, 137);
            this.logging.Size = new System.Drawing.Size(214, 17);
            this.logging.Text = "Log web requests to TCIWebClient.log";
            this.logging.TabIndex = 7;
            this.logging.AutoSize = true;
            //
            // info
            //
            this.info.Name = "info";
            this.info.Location = new System.Drawing.Point(15, 168);
            this.info.Size = new System.Drawing.Size(391, 91);
            this.info.Text = "HTTP is local only. For remote use, enable authenticated WSS in TCI and use a trusted certificate matching the host name.\r\n\r\nTCI also listens on its standard port without authentication. Limit access to trusted devices in your firewall.";
            this.info.TabIndex = 8;
            //
            // ok
            //
            this.ok.Name = "ok";
            this.ok.Location = new System.Drawing.Point(248, 273);
            this.ok.Size = new System.Drawing.Size(76, 25);
            this.ok.Text = "OK";
            this.ok.TabIndex = 9;
            //
            // cancel
            //
            this.cancel.Name = "cancel";
            this.cancel.Location = new System.Drawing.Point(330, 273);
            this.cancel.Size = new System.Drawing.Size(76, 25);
            this.cancel.Text = "Cancel";
            this.cancel.TabIndex = 10;
            this.cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            //
            // WebClientSettings
            //
            this.Name = "WebClientSettings";
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.ClientSize = new System.Drawing.Size(420, 310);
            this.Text = "TCI Web Client Server";
            this.AcceptButton = this.ok;
            this.CancelButton = this.cancel;
            this.Controls.Add(this.lblBind);
            this.Controls.Add(this.bind);
            this.Controls.Add(this.picker);
            this.Controls.Add(this.https);
            this.Controls.Add(this.lblHost);
            this.Controls.Add(this.host);
            this.Controls.Add(this.startup);
            this.Controls.Add(this.logging);
            this.Controls.Add(this.info);
            this.Controls.Add(this.ok);
            this.Controls.Add(this.cancel);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.ToolTip tips;
        private System.Windows.Forms.LabelTS lblBind;
        private System.Windows.Forms.TextBoxTS bind;
        private System.Windows.Forms.ButtonTS picker;
        private System.Windows.Forms.CheckBoxTS https;
        private System.Windows.Forms.LabelTS lblHost;
        private System.Windows.Forms.TextBoxTS host;
        private System.Windows.Forms.CheckBoxTS startup;
        private System.Windows.Forms.CheckBoxTS logging;
        private System.Windows.Forms.LabelTS info;
        private System.Windows.Forms.ButtonTS ok;
        private System.Windows.Forms.ButtonTS cancel;
    }
}
