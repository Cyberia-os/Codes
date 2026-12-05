using System.Net;
using System.Net.Sockets;
using System.Text;

namespace SimpleQuoteApp
{
    internal class Program
    {
        static async Task Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("1 - Запустить СЕРВЕР");
            Console.WriteLine("2 - Запустить КЛИЕНТ");
            Console.Write("Выбор: ");

            if (Console.ReadLine() == "1")
                await RunServerAsync();
            else
                await RunClientAsync();
        }

        static async Task RunServerAsync()
        {
            Console.Title = "СЕРВЕР";
            var server = new QuoteServer(port: 8888, maxClients: 2, maxQuotes: 3);
            server.OnLog += msg => Console.WriteLine(msg);

            _ = server.StartAsync();

            Console.WriteLine("Нажмите Enter для остановки сервера...\n");
            Console.ReadLine();
            server.Stop();
        }

        static async Task RunClientAsync()
        {
            Console.Title = "КЛИЕНТ";
            var client = new QuoteClient();

            client.OnMessage += msg => Console.WriteLine($"\n{msg}");
            client.OnError += err => Console.WriteLine($"\n[ОШИБКА]: {err}");

            Console.Write("Логин (admin / user): ");
            string login = Console.ReadLine() ?? "";

            Console.Write("Пароль (1234 / pass): ");
            string pass = Console.ReadLine() ?? "";

            if (await client.ConnectAsync("127.0.0.1", 8888, login, pass))
            {
                Console.WriteLine("Enter - получить цитату | exit - выход");
                while (client.IsConnected)
                {
                    Console.Write("\nКоманда: ");
                    string cmd = Console.ReadLine() ?? "";

                    if (cmd.ToLower() == "exit")
                    {
                        await client.DisconnectAsync();
                        break;
                    }

                    await client.GetQuoteAsync();
                }
            }

            Console.WriteLine("Работа завершена. Нажмите Enter...");
            Console.ReadLine();
        }
    }

    public class QuoteServer
    {
        private readonly TcpListener _listener;
        private readonly int _maxClients;
        private readonly int _maxQuotes;
        private int _activeClients = 0;

        private readonly List<string> _quotes = new()
        {
            "Код подобен юмору. Когда его приходится объяснять, он плох.",
            "Сначала решите проблему. Затем пишите код.",
            "Работает? Не трогай.",
            "В середине трудности лежит возможность. - А. Эйнштейн"
        };

        private readonly Dictionary<string, string> _users = new()
        {
            { "admin", "1234" },
            { "user", "pass" }
        };

        public event Action<string>? OnLog;

        public QuoteServer(int port, int maxClients, int maxQuotes)
        {
            _listener = new TcpListener(IPAddress.Any, port);
            _maxClients = maxClients;
            _maxQuotes = maxQuotes;
        }

        public async Task StartAsync()
        {
            _listener.Start();
            OnLog?.Invoke($"Сервер запущен. Лимит клиентов: {_maxClients}, цитат: {_maxQuotes}.");

            while (true)
            {
                try
                {
                    TcpClient client = await _listener.AcceptTcpClientAsync();
                    _ = ProcessClientAsync(client);
                }
                catch { break; }
            }
        }

        public void Stop() => _listener.Stop();

        private async Task ProcessClientAsync(TcpClient client)
        {
            string ip = client.Client.RemoteEndPoint?.ToString() ?? "неизвестен";
            using (client)
            using (NetworkStream stream = client.GetStream())
            {
                if (_activeClients >= _maxClients)
                {
                    await NetHelper.SendAsync(stream, "FULL: Сервер под максимальной нагрузкой. Попробуйте позже.");
                    OnLog?.Invoke($"[ОТКАЗ] {ip} - сервер переполнен.");
                    return;
                }

                _activeClients++;
                DateTime startTime = DateTime.Now;
                List<string> history = new();
                string login = "Гость";

                try
                {
                    login = await NetHelper.ReceiveAsync(stream);
                    string pass = await NetHelper.ReceiveAsync(stream);

                    if (!_users.TryGetValue(login, out string? realPass) || realPass != pass)
                    {
                        await NetHelper.SendAsync(stream, "FAIL: Неверный логин или пароль.");
                        OnLog?.Invoke($"[ОТКАЗ] {ip} - ошибка входа ({login}).");
                        return;
                    }

                    await NetHelper.SendAsync(stream, $"OK: Добро пожаловать, {login}!");
                    OnLog?.Invoke($"[ВХОД] {login} ({ip}) в {startTime:HH:mm:ss}");

                    while (true)
                    {
                        string command = await NetHelper.ReceiveAsync(stream);
                        if (command == "EXIT" || string.IsNullOrEmpty(command)) break;

                        if (command == "GET")
                        {
                            if (history.Count >= _maxQuotes)
                            {
                                await NetHelper.SendAsync(stream, $"LIMIT: Достигнут лимит ({_maxQuotes} цитат). Отключение.");
                                break;
                            }

                            string quote = _quotes[Random.Shared.Next(_quotes.Count)];
                            history.Add(quote);
                            await NetHelper.SendAsync(stream, quote);
                        }
                    }
                }
                catch { }
                finally
                {
                    _activeClients--;
                    string quotesList = history.Count > 0 ? string.Join(" | ", history) : "нет";
                    OnLog?.Invoke($"[ВЫХОД] {login} ({ip}) | Вход: {startTime:HH:mm:ss}, Выход: {DateTime.Now:HH:mm:ss} | Цитаты: {quotesList}");
                }
            }
        }
    }

    public class QuoteClient
    {
        private TcpClient? _client;
        private NetworkStream? _stream;

        public event Action<string>? OnMessage;
        public event Action<string>? OnError;
        public bool IsConnected => _client?.Connected ?? false;

        public async Task<bool> ConnectAsync(string host, int port, string login, string pass)
        {
            try
            {
                _client = new TcpClient();
                await _client.ConnectAsync(host, port);
                _stream = _client.GetStream();

                await NetHelper.SendAsync(_stream, login);
                await NetHelper.SendAsync(_stream, pass);

                string answer = await NetHelper.ReceiveAsync(_stream);

                if (answer.StartsWith("OK:"))
                {
                    OnMessage?.Invoke(answer);
                    return true;
                }

                OnError?.Invoke(answer);
                Close();
                return false;
            }
            catch (Exception ex)
            {
                OnError?.Invoke(ex.Message);
                return false;
            }
        }

        public async Task GetQuoteAsync()
        {
            if (_stream == null || !IsConnected) return;

            try
            {
                await NetHelper.SendAsync(_stream, "GET");
                string answer = await NetHelper.ReceiveAsync(_stream);

                if (string.IsNullOrEmpty(answer) || answer.StartsWith("LIMIT:"))
                {
                    OnError?.Invoke(answer);
                    Close();
                }
                else
                {
                    OnMessage?.Invoke(answer);
                }
            }
            catch
            {
                OnError?.Invoke("Связь с сервером потеряна.");
                Close();
            }
        }

        public async Task DisconnectAsync()
        {
            if (_stream != null && IsConnected)
                await NetHelper.SendAsync(_stream, "EXIT");
            Close();
        }

        private void Close()
        {
            _stream?.Close();
            _client?.Close();
        }
    }

    public static class NetHelper
    {
        public static async Task SendAsync(NetworkStream stream, string text)
        {
            byte[] data = Encoding.UTF8.GetBytes(text);
            await stream.WriteAsync(data);
        }

        public static async Task<string> ReceiveAsync(NetworkStream stream)
        {
            byte[] buffer = new byte[1024];
            int bytesRead = await stream.ReadAsync(buffer);
            return bytesRead > 0 ? Encoding.UTF8.GetString(buffer, 0, bytesRead) : string.Empty;
        }
    }
}
