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
