/*  SetupWebClient.cs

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

// MW0LGE(ai) Setup / Serial, Network, MIDI CAT / Network
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace Thetis
{
    public partial class Setup
    {
        internal sealed class WebOptions
        {
            public string Bind = "127.0.0.1:50004";
            public string Host = "";
            public bool Https;
            public bool AutoStart;
            public bool Logging;

            public IPEndPoint Endpoint()
            {
                string[] parts = (Bind ?? "").Split(':');
                if (parts.Length != 2 || !IPAddress.TryParse(parts[0], out IPAddress address) ||
                    address.AddressFamily != AddressFamily.InterNetwork || !int.TryParse(parts[1], out int port) ||
                    port < 1 || port > 65535)
                    throw new FormatException("Enter a local IPv4 address and port, for example 127.0.0.1:50004.");
                if (!Https && !IPAddress.IsLoopback(address))
                    throw new FormatException("Enable HTTPS to serve the client on your network.");
                if (!string.IsNullOrEmpty(Host) && Uri.CheckHostName(Host) != UriHostNameType.Dns &&
                    Uri.CheckHostName(Host) != UriHostNameType.IPv4)
                    throw new FormatException("Enter just the certificate host name, without a protocol, port or path.");
                return new IPEndPoint(address, port);
            }

            public string Url(IPEndPoint endpoint)
            {
                string host = endpoint.Address.Equals(IPAddress.Any) ? Dns.GetHostName() : endpoint.Address.ToString();
                if (Https && !string.IsNullOrEmpty(Host)) host = Host;
                return new UriBuilder(Https ? "https" : "http", host, endpoint.Port).Uri.AbsoluteUri;
            }
        }

        private const string WebOptionsKey = "tci_web_client";
        private WebOptions _web_options = new WebOptions();
        private TCIWebServer _web_server;

        private void initWebClient()
        {
            toolTip1.SetToolTip(chkTCIWebRunning, "Start or stop the website. The TCI server runs separately.");
            toolTip1.SetToolTip(btnTCIWebSettings, "Choose the web address, HTTPS, startup and request logging.");
            toolTip1.SetToolTip(btnTCIWebOpen, "Open the client in your default browser.");
            toolTip1.SetToolTip(btnTCIWebCopy, "Copy the web address. A loopback address works on this computer only.");
            toolTip1.SetToolTip(lblTCIWebStatus, "The website needs a matching TCI listener for automatic connection setup.");
            chkTCIWebRunning.Click += (sender, e) => { if (chkTCIWebRunning.Checked) startWebServer(); else StopWebServer(); };
            btnTCIWebSettings.Click += (sender, e) => editWebOptions();
            btnTCIWebOpen.Click += (sender, e) => useWebUrl(true);
            btnTCIWebCopy.Click += (sender, e) => useWebUrl(false);
            Disposed += (sender, e) => _web_server?.Dispose();
            updateWebStatus();
        }

        private void restoreWebOptions(Dictionary<string, string> options)
        {
            WebOptions restored = new WebOptions();
            if (options.TryGetValue(WebOptionsKey, out string json))
            {
                try
                {
                    restored = JsonConvert.DeserializeObject<WebOptions>(json) ?? new WebOptions();
                    restored.Endpoint();
                }
                catch (Exception) { restored = new WebOptions(); }
            }
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => applyWebOptions(restored)));
                return;
            }
            applyWebOptions(restored);
        }

        private void applyWebOptions(WebOptions options)
        {
            bool restart = _web_server != null;
            if (restart) StopWebServer();
            _web_options = options;
            if (restart) startWebServer();
            else updateWebStatus();
        }

        private void useWebUrl(bool open)
        {
            try
            {
                if (open) Process.Start(new ProcessStartInfo(txtTCIWebUrl.Text) { UseShellExecute = true });
                else Clipboard.SetText(txtTCIWebUrl.Text);
            }
            catch (Exception ex) { webError(ex); }
        }

        private void webError(Exception ex)
        {
            MessageBox.Show(ex.Message, "TCI Web Client", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private int webClientPort(IPAddress address, bool https)
        {
            return console.TCIServer?.WebClientPort(address, https) ?? 0;
        }

        private void updateWebStatus()
        {
            bool running = _web_server != null;
            chkTCIWebRunning.Checked = running;
            btnTCIWebOpen.Enabled = btnTCIWebCopy.Enabled = running;
            grpTCIWeb.Text = running ? "TCI Web Client " + _web_server.Version : "TCI Web Client";
            IPEndPoint endpoint = _web_options.Endpoint();
            txtTCIWebUrl.Text = _web_options.Url(endpoint);
            toolTip1.SetToolTip(txtTCIWebUrl, txtTCIWebUrl.Text);
            lblTCIWebStatus.Text = !running ? "Stopped" : webClientPort(endpoint.Address, _web_options.Https) == 0
                ? (_web_options.Https ? "WSS unavailable" : "WS unavailable")
                : (_web_options.Https ? "HTTPS" : "HTTP (local)");
        }

        internal void StartupWebServer()
        {
            if (_web_options.AutoStart) startWebServer();
        }

        private void startWebServer()
        {
            if (_web_server != null) return;
            try
            {
                _web_server = new TCIWebServer(_web_options.Endpoint(), _web_options.Https,
                    console.AppDataPath, _web_options.Logging, webClientPort);
            }
            catch (Exception ex) { webError(ex); }
            updateWebStatus();
        }

        internal void StopWebServer()
        {
            _web_server?.Dispose();
            _web_server = null;
            updateWebStatus();
        }

        private void editWebOptions()
        {
            using (WebClientSettings form = new WebClientSettings(_web_options, console.AppDataPath, webError))
            {
                try
                {
                    form.Text += " " + (_web_server?.Version ??
                        TCIWebServer.ClientVersion(File.ReadAllText(Path.Combine(TCIWebServer.Root, "index.html"))));
                }
                catch (Exception) { form.Text += " (client unavailable)"; }
                if (form.ShowDialog(this) != DialogResult.OK) return;
                if (!m_lstUpdatedControls.Contains(WebOptionsKey)) m_lstUpdatedControls.Add(WebOptionsKey);
                applyWebOptions(form.Options);
            }
        }
    }
}
