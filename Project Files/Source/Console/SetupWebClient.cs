// MW0LGE(ai) Setup / Serial, Network, MIDI CAT / Network
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace Thetis
{
    public partial class Setup
    {
        private sealed class WebOptions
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
        private GroupBoxTS _web_group;
        private CheckBoxTS _web_running;
        private TextBoxTS _web_url;
        private ButtonTS _web_open, _web_copy;
        private LabelTS _web_status;

        private void initWebClient()
        {
            _web_group = new GroupBoxTS { Name = "grpTCIWeb", Text = "TCI Web Client", Left = 393, Top = 316, Width = 323, Height = 83 };
            _web_running = new CheckBoxTS { Name = "chkTCIWebRunning", Text = "Server Running", Left = 9, Top = 20, AutoSize = true };
            _web_status = new LabelTS { Name = "lblTCIWebStatus", Left = 122, Top = 22, Width = 112, Height = 18 };
            var settings = new ButtonTS { Name = "btnTCIWebSettings", Text = "Settings...", Left = 235, Top = 16, Width = 78, Height = 24 };
            _web_url = new TextBoxTS { Name = "txtTCIWebUrl", ReadOnly = true, Left = 10, Top = 49, Width = 191 };
            _web_open = new ButtonTS { Name = "btnTCIWebOpen", Text = "Open", Left = 207, Top = 47, Width = 51, Height = 24 };
            _web_copy = new ButtonTS { Name = "btnTCIWebCopy", Text = "Copy", Left = 262, Top = 47, Width = 51, Height = 24 };
            _web_group.Controls.AddRange(new Control[] { _web_running, _web_status, settings, _web_url, _web_open, _web_copy });
            tpTCITCPIPN1MM.Controls.Add(_web_group);
            toolTip1.SetToolTip(_web_running, "Start or stop the website. The TCI server runs separately.");
            toolTip1.SetToolTip(settings, "Choose the web address, HTTPS, startup and request logging.");
            toolTip1.SetToolTip(_web_open, "Open the client in your default browser.");
            toolTip1.SetToolTip(_web_copy, "Copy the web address. A loopback address works on this computer only.");
            toolTip1.SetToolTip(_web_status, "The website needs a matching TCI listener for automatic connection setup.");
            _web_running.Click += (sender, e) => { if (_web_running.Checked) startWebServer(); else StopWebServer(); };
            settings.Click += (sender, e) => editWebOptions();
            _web_open.Click += (sender, e) => useWebUrl(true);
            _web_copy.Click += (sender, e) => useWebUrl(false);
            Disposed += (sender, e) => _web_server?.Dispose();
            updateWebStatus();
        }

        private void restoreWebOptions(Dictionary<string, string> options)
        {
            var restored = new WebOptions();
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
                if (open) Process.Start(new ProcessStartInfo(_web_url.Text) { UseShellExecute = true });
                else Clipboard.SetText(_web_url.Text);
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
            _web_running.Checked = running;
            _web_open.Enabled = _web_copy.Enabled = running;
            _web_group.Text = running ? "TCI Web Client " + _web_server.Version : "TCI Web Client";
            var endpoint = _web_options.Endpoint();
            _web_url.Text = _web_options.Url(endpoint);
            toolTip1.SetToolTip(_web_url, _web_url.Text);
            _web_status.Text = !running ? "Stopped" : webClientPort(endpoint.Address, _web_options.Https) == 0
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
            using (var form = new Form())
            using (var tips = new ToolTip())
            {
                form.Text = "TCI Web Client Server";
                try
                {
                    form.Text += " " + (_web_server?.Version ??
                        TCIWebServer.ClientVersion(File.ReadAllText(Path.Combine(TCIWebServer.Root, "index.html"))));
                }
                catch (Exception) { form.Text += " (client unavailable)"; }
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.StartPosition = FormStartPosition.CenterParent;
                form.ShowInTaskbar = form.MaximizeBox = form.MinimizeBox = false;
                form.AutoScaleMode = AutoScaleMode.Dpi;
                form.AutoScaleDimensions = new SizeF(96, 96);
                form.ClientSize = new Size(420, 310);
                var bind = new TextBoxTS { Text = _web_options.Bind, Left = 138, Top = 14, Width = 186 };
                var picker = new ButtonTS { Text = "IPv4...", Left = 330, Top = 12, Width = 76 };
                var https = new CheckBoxTS { Text = "HTTPS using the TCI certificate", Checked = _web_options.Https, Left = 15, Top = 48, AutoSize = true };
                var host = new TextBoxTS { Text = _web_options.Host, Left = 138, Top = 76, Width = 268, Enabled = https.Checked };
                var startup = new CheckBoxTS { Text = "Start the web server with Thetis", Checked = _web_options.AutoStart, Left = 15, Top = 110, AutoSize = true };
                var logging = new CheckBoxTS { Text = "Log web requests to TCIWebClient.log", Checked = _web_options.Logging, Left = 15, Top = 137, AutoSize = true };
                var info = new LabelTS { Left = 15, Top = 168, Width = 391, Height = 91,
                    Text = "HTTP is local only. For remote use, enable authenticated WSS in TCI and use a trusted certificate matching the host name.\r\n\r\nTCI also listens on its standard port without authentication. Limit access to trusted devices in your firewall." };
                var ok = new ButtonTS { Text = "OK", Left = 248, Top = 273, Width = 76, Height = 25 };
                var cancel = new ButtonTS { Text = "Cancel", Left = 330, Top = 273, Width = 76, Height = 25, DialogResult = DialogResult.Cancel };
                form.Controls.AddRange(new Control[] {
                    new LabelTS { Text = "Bind IP and port", Left = 15, Top = 17, AutoSize = true }, bind, picker, https,
                    new LabelTS { Text = "Host (optional)", Left = 15, Top = 79, AutoSize = true }, host,
                    startup, logging, info, ok, cancel
                });
                form.AcceptButton = ok;
                form.CancelButton = cancel;
                tips.SetToolTip(bind, "127.0.0.1 is this computer only. Use a LAN address or 0.0.0.0 for all IPv4 interfaces.");
                tips.SetToolTip(picker, "Pick a local network address and port.");
                tips.SetToolTip(https, Path.Combine(console.AppDataPath, "certificates", "tciserver.pfx"));
                tips.SetToolTip(host, "Name used for Open and Copy, for example radio.example.com. Leave empty to use the bind address.");
                tips.SetToolTip(startup, "Start automatically the next time Thetis opens.");
                tips.SetToolTip(logging, Path.Combine(console.AppDataPath, "TCIWebClient.log"));
                picker.Click += (sender, e) =>
                {
                    using (var dialog = new frmIPv4Picker())
                    {
                        dialog.Init(bind.Text);
                        if (dialog.ShowDialog(form) == DialogResult.OK) bind.Text = dialog.IP;
                    }
                };
                https.CheckedChanged += (sender, e) => host.Enabled = https.Checked;
                bind.TextChanged += (sender, e) =>
                {
                    if (IPAddress.TryParse(bind.Text.Split(':')[0], out IPAddress ip) && !IPAddress.IsLoopback(ip))
                        https.Checked = true;
                };
                WebOptions options = null;
                ok.Click += (sender, e) =>
                {
                    options = new WebOptions { Bind = bind.Text.Trim(), Host = host.Text.Trim(), Https = https.Checked,
                        AutoStart = startup.Checked, Logging = logging.Checked };
                    try { options.Url(options.Endpoint()); }
                    catch (FormatException ex) { webError(ex); return; }
                    form.DialogResult = DialogResult.OK;
                };
                // MW0LGE(ai) Use standard Windows colours for this dialog.
                if (form.ShowDialog(this) != DialogResult.OK) return;
                if (!m_lstUpdatedControls.Contains(WebOptionsKey)) m_lstUpdatedControls.Add(WebOptionsKey);
                applyWebOptions(options);
            }
        }
    }
}
