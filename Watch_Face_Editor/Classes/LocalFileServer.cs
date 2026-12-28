using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Watch_Face_Editor
{
    /// <summary>Раздает один файл по HTTP в локальной сети, чтобы Zepp мог скачать циферблат прямо с компьютера.
    /// Используется TcpListener, т.к. HttpListener для сетевых адресов требует прав администратора</summary>
    public sealed class LocalFileServer : IDisposable
    {
        private const int MaxHeaderSize = 16 * 1024;
        private const int ClientTimeout = 15000;
        private const int TlsHandshake = 0x16;

        private readonly TcpListener listener;
        private readonly byte[] content;
        private readonly string path;
        private volatile bool stopped;

        /// <summary>Файл полностью передан. Параметр — deviceSource часов из запроса Zepp или null.
        /// Вызывается не из потока интерфейса</summary>
        public event Action<int?> Downloaded;

        /// <summary>Клиент попытался подключиться по HTTPS. Вызывается не из потока интерфейса</summary>
        public event Action HttpsRequested;

        /// <summary>Адрес файла</summary>
        public string Url { get; private set; }

        public LocalFileServer(IPAddress address, byte[] content, string extension)
        {
            this.content = content;
            // случайное имя: Zepp не возьмет старый файл из кэша, а посторонние не угадают адрес
            path = "/" + RandomName() + extension;
            listener = new TcpListener(address, 0);
            listener.Start();
            Url = "http://" + listener.LocalEndpoint + path;
            Task.Run(AcceptLoop);
        }

        public void Dispose()
        {
            stopped = true;
            listener.Stop();
        }

        private async Task AcceptLoop()
        {
            while (!stopped)
            {
                TcpClient client;
                try
                {
                    client = await listener.AcceptTcpClientAsync().ConfigureAwait(false);
                }
                catch (Exception)
                {
                    if (stopped) return;
                    // клиент отключился раньше, чем соединение было принято
                    await Task.Delay(100).ConfigureAwait(false);
                    continue;
                }
                Task ignored = Task.Run(() => Serve(client));
            }
        }

        private void Serve(TcpClient client)
        {
            try
            {
                using (client)
                using (NetworkStream stream = client.GetStream())
                {
                    client.ReceiveTimeout = ClientTimeout;
                    client.SendTimeout = ClientTimeout;

                    int first = stream.ReadByte();
                    if (first < 0) return;
                    if (first == TlsHandshake)
                    {
                        HttpsRequested?.Invoke();
                        return;
                    }

                    string requestLine = ReadRequestLine(stream, first);
                    if (requestLine == null) return;

                    // Zepp дописывает к адресу параметры: /имя.zpk?deviceSource=9568513
                    // Заголовки не разбираем и не записываем в лог: в них Zepp передает токен аккаунта
                    string[] parts = requestLine.Split(' ');
                    string method = parts[0];
                    string[] target = (parts.Length > 1 ? parts[1] : "").Split(new[] { '?' }, 2);

                    string status = "200 OK";
                    if (method != "GET" && method != "HEAD") status = "405 Method Not Allowed";
                    else if (target[0] != path) status = "404 Not Found";
                    byte[] body = status == "200 OK" ? content : new byte[0];

                    byte[] header = Encoding.ASCII.GetBytes(
                        "HTTP/1.1 " + status + "\r\n" +
                        "Content-Type: application/zip\r\n" +
                        "Content-Length: " + body.Length + "\r\n" +
                        "Cache-Control: no-store\r\n" +
                        "Connection: close\r\n\r\n");
                    stream.Write(header, 0, header.Length);
                    if (method != "GET" || body.Length == 0) return;

                    stream.Write(body, 0, body.Length);
                    client.Client.Shutdown(SocketShutdown.Send);
                    // клиент закрывает соединение, когда получил все данные
                    try { stream.ReadByte(); }
                    catch (IOException ex) when ((ex.InnerException as SocketException)?.SocketErrorCode == SocketError.TimedOut) { }

                    Downloaded?.Invoke(GetDeviceSource(target.Length > 1 ? target[1] : ""));
                }
            }
            catch (Exception ex) when (ex is IOException || ex is SocketException || ex is ObjectDisposedException)
            {
                // телефон разорвал соединение, он может повторить запрос
            }
        }

        /// <summary>Читает запрос до конца заголовков и возвращает его первую строку</summary>
        private static string ReadRequestLine(NetworkStream stream, int first)
        {
            StringBuilder request = new StringBuilder();
            request.Append((char)first);
            byte[] buffer = new byte[4096];
            while (request.ToString().IndexOf("\r\n\r\n", StringComparison.Ordinal) < 0)
            {
                if (request.Length > MaxHeaderSize) return null;
                int read = stream.Read(buffer, 0, buffer.Length);
                if (read == 0) return null;
                request.Append(Encoding.ASCII.GetString(buffer, 0, read));
            }
            string text = request.ToString();
            return text.Substring(0, text.IndexOf("\r\n", StringComparison.Ordinal));
        }

        private static int? GetDeviceSource(string query)
        {
            foreach (string parameter in query.Split('&'))
            {
                string[] pair = parameter.Split('=');
                if (pair.Length == 2 && pair[0] == "deviceSource" && int.TryParse(pair[1], out int id)) return id;
            }
            return null;
        }

        private static string RandomName()
        {
            byte[] bytes = new byte[8];
            using (RandomNumberGenerator random = RandomNumberGenerator.Create()) random.GetBytes(bytes);
            return BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
        }

        /// <summary>IPv4 адреса компьютера. Первыми идут адреса, по которым телефон скорее всего найдет компьютер:
        /// Wi-Fi и Ethernet с выходом в сеть, затем VPN и виртуальные адаптеры</summary>
        public static List<LocalAddress> GetLocalAddresses()
        {
            List<KeyValuePair<int, LocalAddress>> addresses = new List<KeyValuePair<int, LocalAddress>>();
            foreach (NetworkInterface adapter in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (adapter.OperationalStatus != OperationalStatus.Up ||
                    adapter.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;

                IPInterfaceProperties properties = adapter.GetIPProperties();
                bool gateway = properties.GatewayAddresses.Any(g =>
                    g.Address.AddressFamily == AddressFamily.InterNetwork && !g.Address.Equals(IPAddress.Any));
                bool physical = adapter.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 ||
                    adapter.NetworkInterfaceType == NetworkInterfaceType.Ethernet ||
                    adapter.NetworkInterfaceType == NetworkInterfaceType.GigabitEthernet;

                foreach (UnicastIPAddressInformation info in properties.UnicastAddresses)
                {
                    if (info.Address.AddressFamily != AddressFamily.InterNetwork) continue;
                    byte[] ip = info.Address.GetAddressBytes();
                    if (ip[0] == 169 && ip[1] == 254) continue; // адрес не получен от роутера

                    int order = (gateway ? 0 : 2) + (physical ? 0 : 1);
                    addresses.Add(new KeyValuePair<int, LocalAddress>(order, new LocalAddress(info.Address, adapter.Name)));
                }
            }
            return addresses.OrderBy(a => a.Key).Select(a => a.Value).ToList();
        }

        /// <summary>Проверяет, что в ссылке указан IPv4 адрес локальной сети</summary>
        public static bool IsLocalHost(string host)
        {
            if (!IPAddress.TryParse(host, out IPAddress address) || address.AddressFamily != AddressFamily.InterNetwork) return false;
            byte[] ip = address.GetAddressBytes();
            return ip[0] == 10 || ip[0] == 127 ||
                (ip[0] == 172 && ip[1] >= 16 && ip[1] <= 31) ||
                (ip[0] == 192 && ip[1] == 168);
        }
    }

    /// <summary>Адрес компьютера в локальной сети для выбора в списке</summary>
    public sealed class LocalAddress
    {
        public IPAddress Address { get; private set; }
        public string AdapterName { get; private set; }

        public LocalAddress(IPAddress address, string adapterName)
        {
            Address = address;
            AdapterName = adapterName;
        }

        public override string ToString()
        {
            return Address + " (" + AdapterName + ")";
        }
    }
}
