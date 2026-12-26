/*  TCIWebServer.cs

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

// MW0LGE(ai) Thetis remote web client. Licensed under the same terms as Thetis.
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace Thetis
{
    // Only the packaged assets are served. No request is ever used as a file name.
    internal sealed class TCIWebServer : IDisposable
    {
        private const int MaxClients = 16;
        private const int MaxHeader = 16384;
        private readonly Dictionary<string, byte[]> _files = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        private readonly HashSet<TcpClient> _clients = new HashSet<TcpClient>();
        private readonly TcpListener _listener;
        private readonly X509Certificate2 _certificate;
        private readonly Func<IPAddress, bool, int> _get_port;
        private readonly string _log_path;
        private readonly object _log_lock = new object();
        private bool _stopped;

        internal static readonly string Root = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "WebClient");
        internal string Version { get; }

        internal static string ClientVersion(string html)
        {
            Match version = Regex.Match(html, @"id=""appVersionText"">(v[\d.]+)");
            if (!version.Success) throw new InvalidDataException("The WebClient index is missing its version.");
            return version.Groups[1].Value;
        }

        internal TCIWebServer(IPEndPoint endpoint, bool https, string app_data, bool logging, Func<IPAddress, bool, int> get_port)
        {
            if (!https && !IPAddress.IsLoopback(endpoint.Address))
                throw new InvalidOperationException("HTTPS is required for network access.");

            _get_port = get_port;
            if (logging) _log_path = Path.Combine(app_data, "TCIWebClient.log");
            foreach (string name in new[] {
                "index.html", "LICENSE.txt", "js/app.bundle.js", "css/app.min.css", "favicon.ico",
                "add-32.png", "delete-32.png", "edit-32.png", "meter-small-float.png", "meter-small.png",
                "mic-off-32.png", "mic-on-32.png", "question.png", "settings-32.png", "speaker-32.png",
                "speaker-mute-32.png", "v-dots.png"
            })
                _files.Add("/" + name, File.ReadAllBytes(Path.Combine(Root, name)));

            string html = Encoding.UTF8.GetString(_files["/index.html"]);
            Version = ClientVersion(html);
            _files["/index.html"] = Encoding.UTF8.GetBytes(html.Replace("</head>", "<meta name=\"thetis-config\" content=\"config.json\"></head>"));

            _listener = new TcpListener(endpoint) { ExclusiveAddressUse = true };
            try
            {
                if (https)
                {
                    string folder = Path.Combine(app_data, "certificates");
                    string pfx = Path.Combine(folder, "tciserver.pfx");
                    string password = Path.Combine(folder, "tciserver_pw.txt");
                    if (!File.Exists(pfx)) throw new FileNotFoundException("Missing TCI certificate: " + pfx);
                    _certificate = new X509Certificate2(pfx, File.Exists(password) ? File.ReadAllText(password) : null);
                    if (!_certificate.HasPrivateKey || DateTime.Now < _certificate.NotBefore || DateTime.Now > _certificate.NotAfter)
                        throw new InvalidOperationException("The TCI certificate is outside its validity period or has no private key.");
                }
                _listener.Start(MaxClients);
                Task.Run(acceptClients);
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        public void Dispose()
        {
            lock (_clients)
            {
                if (_stopped) return;
                _stopped = true;
                _listener.Stop();
                foreach (TcpClient client in new List<TcpClient>(_clients)) client.Close();
                if (_clients.Count == 0) _certificate?.Dispose();
            }
        }

        private async Task acceptClients()
        {
            while (true)
            {
                TcpClient client;
                try { client = await _listener.AcceptTcpClientAsync().ConfigureAwait(false); }
                catch (ObjectDisposedException) { return; }
                catch (InvalidOperationException) { return; }
                catch (SocketException)
                {
                    lock (_clients) if (_stopped) return;
                    await Task.Delay(250).ConfigureAwait(false);
                    continue;
                }

                lock (_clients)
                {
                    if (_stopped || _clients.Count >= MaxClients)
                    {
                        client.Close();
                        if (_stopped) return;
                        continue;
                    }
                    _clients.Add(client);
                }
                _ = serveClient(client);
            }
        }

        private async Task serveClient(TcpClient client)
        {
            try
            {
                using (Timer deadline = new Timer(_ => client.Close(), null, 15000, Timeout.Infinite))
                using (NetworkStream network = client.GetStream())
                using (SslStream tls = _certificate == null ? null : new SslStream(network, true))
                {
                    if (tls != null)
                        await tls.AuthenticateAsServerAsync(_certificate, false, SslProtocols.None, false).ConfigureAwait(false);

                    Stream stream = tls == null ? (Stream)network : tls;
                    IPEndPoint local = (IPEndPoint)client.Client.LocalEndPoint;
                    string remote = ((IPEndPoint)client.Client.RemoteEndPoint).Address.ToString();
                    string header = await readHeader(stream).ConfigureAwait(false);
                    if (header == null) return;
                    string[] request = header.Substring(0, header.IndexOf("\r\n", StringComparison.Ordinal)).Split(' ');
                    string status = "400 Bad Request";
                    string path = "";
                    byte[] data = null;
                    bool head = request[0] == "HEAD";
                    if (request.Length == 3 && (request[2] == "HTTP/1.1" || request[2] == "HTTP/1.0"))
                    {
                        path = request[1].Split('?')[0];
                        if (path == "/") path = "/index.html";
                        if (!head && request[0] != "GET") status = "405 Method Not Allowed";
                        else if (path == "/config.json")
                        {
                            int port = _get_port(local.Address, tls != null);
                            data = Encoding.UTF8.GetBytes("{\"tciPort\":" + port + "}");
                            status = "200 OK";
                        }
                        else status = _files.TryGetValue(path, out data) ? "200 OK" : "404 Not Found";
                    }
                    if (_log_path != null) log(remote, status, data == null ? "-" : path);

                    string cache = path == "/config.json" ? "no-store" : "no-cache";
                    if ((path == "/js/app.bundle.js" || path == "/css/app.min.css") &&
                        request[1] == path + "?v=" + Version.Substring(1))
                        cache = "private, max-age=86400";
                    string headers = "HTTP/1.1 " + status + "\r\nConnection: close\r\n" +
                        "X-Content-Type-Options: nosniff\r\nX-Frame-Options: DENY\r\nReferrer-Policy: no-referrer\r\n" +
                        "Cache-Control: " + cache + "\r\n" +
                        (status.StartsWith("405") ? "Allow: GET, HEAD\r\n" : "") +
                        "Content-Type: " + contentType(data == null ? "" : path) + "\r\n" +
                        "Content-Length: " + (data?.Length ?? 0) + "\r\n\r\n";
                    byte[] response = Encoding.ASCII.GetBytes(headers);
                    await stream.WriteAsync(response, 0, response.Length).ConfigureAwait(false);
                    if (!head && data != null) await stream.WriteAsync(data, 0, data.Length).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                // A closed connection, timeout or failed TLS handshake affects only this request.
                System.Diagnostics.Debug.WriteLine("TCI Web Client: " + ex.Message);
            }
            finally
            {
                client.Close();
                lock (_clients)
                {
                    _clients.Remove(client);
                    if (_stopped && _clients.Count == 0) _certificate?.Dispose();
                }
            }
        }

        private static async Task<string> readHeader(Stream stream)
        {
            byte[] bytes = new byte[MaxHeader];
            int length = 0;
            while (length < bytes.Length)
            {
                int count = await stream.ReadAsync(bytes, length, bytes.Length - length).ConfigureAwait(false);
                if (count == 0) return null;
                int start = Math.Max(3, length);
                length += count;
                for (int i = start; i < length; i++)
                    if (bytes[i - 3] == 13 && bytes[i - 2] == 10 && bytes[i - 1] == 13 && bytes[i] == 10)
                        return Encoding.ASCII.GetString(bytes, 0, i + 1);
            }
            return null;
        }

        private static string contentType(string path)
        {
            switch (Path.GetExtension(path))
            {
                case ".html": return "text/html; charset=utf-8";
                case ".css": return "text/css; charset=utf-8";
                case ".js": return "text/javascript; charset=utf-8";
                case ".json": return "application/json";
                case ".png": return "image/png";
                case ".ico": return "image/x-icon";
                default: return "text/plain; charset=utf-8";
            }
        }

        private void log(string remote, string status, string path)
        {
            lock (_log_lock)
            {
                try
                {
                    if (File.Exists(_log_path) && new FileInfo(_log_path).Length > 1024 * 1024)
                        File.WriteAllText(_log_path, "");
                    File.AppendAllText(_log_path, $"{DateTime.Now:s} {remote} {status} {path}{Environment.NewLine}");
                }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }
    }
}
