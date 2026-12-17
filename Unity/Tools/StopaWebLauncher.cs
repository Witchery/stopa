using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace Stopa.WebLauncher
{
    internal static class Program
    {
        private static string rootDir;

        private static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Title = "STOPA - lokalny server";

            bool openBrowser = true;
            int requestedPort = 0;
            string customRoot = null;

            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == "--no-browser")
                    openBrowser = false;
                else if (args[i] == "--port" && i + 1 < args.Length)
                    int.TryParse(args[++i], out requestedPort);
                else if (args[i] == "--root" && i + 1 < args.Length)
                    customRoot = args[++i];
            }

            string exeDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] candidates = customRoot != null
                ? new[] { customRoot }
                : new[]
                {
                    Path.Combine(exeDir, "game"),
                    exeDir,
                    Path.Combine(exeDir, "Builds", "WebGL")
                };

            foreach (string candidate in candidates)
            {
                string full = Path.GetFullPath(candidate);
                if (File.Exists(Path.Combine(full, "index.html")))
                {
                    rootDir = full.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                    break;
                }
            }

            if (rootDir == null)
            {
                Console.WriteLine("Chyba: nenasiel sa subor index.html (priecinok game/ alebo Builds/WebGL/).");
                Console.WriteLine("Rozbal cely ZIP archiv pred spustenim.");
                Console.WriteLine("Stlac Enter pre ukoncenie...");
                Console.ReadLine();
                return 1;
            }

            var listener = new TcpListener(IPAddress.Loopback, requestedPort);
            listener.Start();
            int port = ((IPEndPoint)listener.LocalEndpoint).Port;
            string url = "http://127.0.0.1:" + port + "/";

            Console.WriteLine("================================================");
            Console.WriteLine("  STOPA - lokalny server pre WebGL je spusteny");
            Console.WriteLine("================================================");
            Console.WriteLine();
            Console.WriteLine("  Odkaz: " + url);
            Console.WriteLine();
            Console.WriteLine("Hra by sa mala automaticky otvorit v prehliadaci.");
            Console.WriteLine("Toto okno nechaj otvorene pocas hrania.");
            Console.WriteLine("Pre ukoncenie zavri toto okno alebo stlac Ctrl+C.");
            Console.WriteLine();

            bool stopping = false;
            Console.CancelKeyPress += (sender, e) =>
            {
                e.Cancel = true;
                stopping = true;
                try { listener.Stop(); } catch { }
            };

            if (openBrowser)
            {
                try
                {
                    Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Prehliadac sa nepodarilo otvorit automaticky (" + ex.Message + ").");
                    Console.WriteLine("Otvor rucne adresu: " + url);
                }
            }

            while (!stopping)
            {
                try
                {
                    TcpClient client = listener.AcceptTcpClient();
                    ThreadPool.QueueUserWorkItem(HandleClient, client);
                }
                catch (SocketException)
                {
                    if (stopping) break;
                }
                catch (ObjectDisposedException)
                {
                    break;
                }
            }

            return 0;
        }

        private static void HandleClient(object state)
        {
            using (var client = (TcpClient)state)
            {
                client.ReceiveTimeout = 10000;
                client.SendTimeout = 60000;
                try
                {
                    using (NetworkStream stream = client.GetStream())
                    {
                        string requestLine = ReadRequestLine(stream);
                        if (string.IsNullOrEmpty(requestLine)) return;

                        string[] parts = requestLine.Split(' ');
                        if (parts.Length < 2) return;
                        string method = parts[0].ToUpperInvariant();
                        string rawTarget = parts[1];

                        if (method != "GET" && method != "HEAD")
                        {
                            WriteSimpleResponse(stream, "405 Method Not Allowed", "Method Not Allowed");
                            return;
                        }

                        int q = rawTarget.IndexOf('?');
                        if (q >= 0) rawTarget = rawTarget.Substring(0, q);
                        string relPath = Uri.UnescapeDataString(rawTarget).TrimStart('/');
                        if (string.IsNullOrEmpty(relPath)) relPath = "index.html";

                        string filePath = Path.GetFullPath(Path.Combine(rootDir, relPath.Replace('/', Path.DirectorySeparatorChar)));
                        string rootPrefix = rootDir + Path.DirectorySeparatorChar;
                        if (!filePath.StartsWith(rootPrefix, StringComparison.OrdinalIgnoreCase))
                        {
                            WriteSimpleResponse(stream, "403 Forbidden", "Forbidden");
                            return;
                        }

                        if (Directory.Exists(filePath))
                            filePath = Path.Combine(filePath, "index.html");

                        if (!File.Exists(filePath))
                        {
                            WriteSimpleResponse(stream, "404 Not Found", "Not Found");
                            return;
                        }

                        var info = new FileInfo(filePath);
                        string contentType = GuessContentType(filePath);
                        bool isGzip = IsGzipFile(filePath);

                        var headers = new StringBuilder();
                        headers.Append("HTTP/1.1 200 OK\r\n");
                        headers.Append("Content-Type: ").Append(contentType).Append("\r\n");
                        headers.Append("Content-Length: ").Append(info.Length).Append("\r\n");
                        if (isGzip)
                            headers.Append("Content-Encoding: gzip\r\n");
                        headers.Append("Cache-Control: no-cache\r\n");
                        headers.Append("Connection: close\r\n\r\n");

                        byte[] headerBytes = Encoding.ASCII.GetBytes(headers.ToString());
                        stream.Write(headerBytes, 0, headerBytes.Length);

                        if (method == "GET")
                        {
                            using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 65536))
                            {
                                byte[] buffer = new byte[65536];
                                int read;
                                while ((read = fs.Read(buffer, 0, buffer.Length)) > 0)
                                    stream.Write(buffer, 0, read);
                            }
                        }
                        stream.Flush();
                    }
                }
                catch
                {
                    // Ignore aborted browser connections.
                }
            }
        }

        private static string ReadRequestLine(NetworkStream stream)
        {
            byte[] buf = new byte[4096];
            int total = 0;
            int headerEnd = -1;
            while (total < buf.Length)
            {
                int n = stream.Read(buf, total, buf.Length - total);
                if (n <= 0) break;
                total += n;
                for (int i = Math.Max(0, total - n - 3); i + 3 < total; i++)
                {
                    if (buf[i] == '\r' && buf[i + 1] == '\n' && buf[i + 2] == '\r' && buf[i + 3] == '\n')
                    {
                        headerEnd = i;
                        break;
                    }
                }
                if (headerEnd >= 0) break;
                for (int i = Math.Max(0, total - n - 1); i + 1 < total; i++)
                {
                    if (buf[i] == '\n' && buf[i + 1] == '\n')
                    {
                        headerEnd = i;
                        break;
                    }
                }
                if (headerEnd >= 0) break;
            }
            if (total == 0) return null;

            int lineEnd = 0;
            while (lineEnd < total && buf[lineEnd] != '\r' && buf[lineEnd] != '\n')
                lineEnd++;
            return Encoding.ASCII.GetString(buf, 0, lineEnd);
        }

        private static void WriteSimpleResponse(NetworkStream stream, string status, string body)
        {
            byte[] bodyBytes = Encoding.UTF8.GetBytes(body);
            string response = "HTTP/1.1 " + status + "\r\nContent-Type: text/plain; charset=utf-8\r\nContent-Length: "
                + bodyBytes.Length + "\r\nConnection: close\r\n\r\n";
            byte[] headBytes = Encoding.ASCII.GetBytes(response);
            stream.Write(headBytes, 0, headBytes.Length);
            stream.Write(bodyBytes, 0, bodyBytes.Length);
            stream.Flush();
        }

        private static bool IsGzipFile(string path)
        {
            if (!path.EndsWith(".unityweb", StringComparison.OrdinalIgnoreCase) &&
                !path.EndsWith(".gz", StringComparison.OrdinalIgnoreCase))
                return false;
            try
            {
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    int b0 = fs.ReadByte();
                    int b1 = fs.ReadByte();
                    return b0 == 0x1F && b1 == 0x8B;
                }
            }
            catch
            {
                return false;
            }
        }

        private static string GuessContentType(string path)
        {
            string lower = path.ToLowerInvariant();
            if (lower.EndsWith(".unityweb"))
                lower = lower.Substring(0, lower.Length - ".unityweb".Length);
            else if (lower.EndsWith(".gz"))
                lower = lower.Substring(0, lower.Length - ".gz".Length);

            if (lower.EndsWith(".html") || lower.EndsWith(".htm")) return "text/html; charset=utf-8";
            if (lower.EndsWith(".js") || lower.EndsWith(".mjs")) return "application/javascript; charset=utf-8";
            if (lower.EndsWith(".wasm")) return "application/wasm";
            if (lower.EndsWith(".css")) return "text/css; charset=utf-8";
            if (lower.EndsWith(".json")) return "application/json; charset=utf-8";
            if (lower.EndsWith(".png")) return "image/png";
            if (lower.EndsWith(".jpg") || lower.EndsWith(".jpeg")) return "image/jpeg";
            if (lower.EndsWith(".ico")) return "image/x-icon";
            if (lower.EndsWith(".svg")) return "image/svg+xml";
            if (lower.EndsWith(".ogg")) return "audio/ogg";
            if (lower.EndsWith(".mp3")) return "audio/mpeg";
            if (lower.EndsWith(".wav")) return "audio/wav";
            if (lower.EndsWith(".ttf")) return "font/ttf";
            if (lower.EndsWith(".woff2")) return "font/woff2";
            return "application/octet-stream";
        }
    }
}
