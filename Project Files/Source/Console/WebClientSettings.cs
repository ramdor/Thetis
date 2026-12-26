/*  WebClientSettings.cs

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

// MW0LGE(ai) Use standard Windows colours for this dialog.
using System;
using System.IO;
using System.Net;
using System.Windows.Forms;

namespace Thetis
{
    internal sealed partial class WebClientSettings : Form
    {
        internal Setup.WebOptions Options { get; private set; }

        public WebClientSettings()
        {
            InitializeComponent();
        }

        internal WebClientSettings(Setup.WebOptions current, string app_data, Action<Exception> report_error) : this()
        {
            bind.Text = current.Bind;
            https.Checked = current.Https;
            host.Text = current.Host;
            host.Enabled = https.Checked;
            startup.Checked = current.AutoStart;
            logging.Checked = current.Logging;
            tips.SetToolTip(bind, "127.0.0.1 is this computer only. Use a LAN address or 0.0.0.0 for all IPv4 interfaces.");
            tips.SetToolTip(picker, "Pick a local network address and port.");
            tips.SetToolTip(https, Path.Combine(app_data, "certificates", "tciserver.pfx"));
            tips.SetToolTip(host, "Name used for Open and Copy, for example radio.example.com. Leave empty to use the bind address.");
            tips.SetToolTip(startup, "Start automatically the next time Thetis opens.");
            tips.SetToolTip(logging, Path.Combine(app_data, "TCIWebClient.log"));
            picker.Click += (sender, e) =>
            {
                using (frmIPv4Picker dialog = new frmIPv4Picker())
                {
                    dialog.Init(bind.Text);
                    if (dialog.ShowDialog(this) == DialogResult.OK) bind.Text = dialog.IP;
                }
            };
            https.CheckedChanged += (sender, e) => host.Enabled = https.Checked;
            bind.TextChanged += (sender, e) =>
            {
                if (IPAddress.TryParse(bind.Text.Split(':')[0], out IPAddress ip) && !IPAddress.IsLoopback(ip))
                    https.Checked = true;
            };
            ok.Click += (sender, e) =>
            {
                Setup.WebOptions options = new Setup.WebOptions { Bind = bind.Text.Trim(), Host = host.Text.Trim(), Https = https.Checked,
                    AutoStart = startup.Checked, Logging = logging.Checked };
                try { options.Url(options.Endpoint()); }
                catch (FormatException ex) { report_error(ex); return; }
                Options = options;
                DialogResult = DialogResult.OK;
            };
        }
    }
}
