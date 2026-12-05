using System.Net;
using System.Net.Sockets;
using System.Text;

namespace SimpleCurrencyApp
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
            Console.Title = "СЕРВЕР: Курс валют";

            Console.Write("Макс. клиентов: ");
            int maxClients = int.Parse(Console.ReadLine() ?? "2");

            Console.Write("Макс. запросов за сессию: ");
            int maxRequests = int.Parse(Console.ReadLine() ?? "3");

            var server = new CurrencyServer(8888, maxClients, maxRequests);
            server.OnLog += msg => Console.WriteLine(msg);

            Console.WriteLine("Добавьте пользователей (пустой логин - запуск сервера):");
            while (true)
            {
                Console.Write("Логин: ");
                string login = Console.ReadLine() ?? "";
                if (string.IsNullOrWhiteSpace(login)) break;

                Console.Write("Пароль: ");
                string pass = Console.ReadLine() ?? "";
                server.AddUser(login, pass);
            }

            _ = server.StartAsync();

            Console.WriteLine("\nСервер работает. Нажмите Enter для выхода...\n");
            Console.ReadLine();
            server.Stop();
        }

        static async Task RunClientAsync()
        {
            Console.Title = "КЛИЕНТ: Курс валют";
            var client = new CurrencyClient();

            client.OnMessage += msg => Console.WriteLine($"\n>> {msg}");
            client.OnError += err => Console.WriteLine($"\n[ОШИБКА]: {err}");

            Console.Write("Логин: ");
            string login = Console.ReadLine() ?? "";

            Console.Write("Пароль: ");
            string pass = Console.ReadLine() ?? "";

            if (await client.ConnectAsync("127.0.0.1", 8888, login, pass))
            {
                Console.WriteLine("Доступные пары: USD EURO, EURO USD, USD RUB, RUB USD");
                Console.WriteLine("Введите пару валют или 'exit' для выхода:");

                while (client.IsConnected)
                {
                    Console.Write("\nЗапрос: ");
                    string input = Console.ReadLine() ?? "";

                    if (input.ToLower() == "exit")
                    {
                        await client.DisconnectAsync();
                        break;
                    }

                    await client.SendRequestAsync(input);
                }
            }

            Console.WriteLine("\nНажмите Enter...");
            Console.ReadLine();
        }
    }

    public class CurrencyServer
    {
        private readonly TcpListener _listener;
        private readonly int _maxClients;
        private readonly int _maxRequests;
        private int _activeClients = 0;

        private readonly Dictionary<string, string> _users = new();
        private readonly Dictionary<string, DateTime> _bans = new();
        private readonly Dictionary<string, string> _rates = new(StringComparer.OrdinalIgnoreCase)
        {
            { "USD EURO", "1 USD = 0.92 EURO" },
            { "EURO USD", "1 EURO = 1.09 USD" },
            { "USD RUB",  "1 USD = 95.50 RUB" },
            { "RUB USD",  "1 RUB = 0.0105 USD" }
        };

        public event Action<string>? OnLog;

        public CurrencyServer(int port, int maxClients, int maxRequests)
        {
            _listener = new TcpListener(IPAddress.Any, port);
            _maxClients = maxClients;
            _maxRequests = maxRequests;
        }

        public void AddUser(string login, string pass) => _users[login] = pass;

        public async Task StartAsync()
        {
            _listener.Start();
            OnLog?.Invoke("Сервер запущен.");

            while (true)
            {
                try
                {
                    TcpClient client = await _listener.AcceptTcpClientAsync();
                    _ = HandleClientAsync(client);
                }
                catch { break; }
            }
        }

        public void Stop() => _listener.Stop();

        private async Task HandleClientAsync(TcpClient client)
        {
            string ip = client.Client.RemoteEndPoint?.ToString() ?? "неизвестен";
            using (client)
            using (NetworkStream stream = client.GetStream())
            using (var reader = new StreamReader(stream, Encoding.UTF8))
            using (var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true })
            {
                if (_activeClients >= _maxClients)
                {
                    await writer.WriteLineAsync("FULL: Сервер под максимальной нагрузкой. Попробуйте позже.");
                    OnLog?.Invoke($"[ОТКАЗ] {ip} — сервер переполнен.");
                    return;
                }

                _activeClients++;
                DateTime startTime = DateTime.Now;
                List<string> history = new();
                string login = "Гость";

                try
                {
                    login = await reader.ReadLineAsync() ?? "";
                    string pass = await reader.ReadLineAsync() ?? "";

                    if (!_users.TryGetValue(login, out string? realPass) || realPass != pass)
                    {
                        await writer.WriteLineAsync("FAIL: Неверный логин или пароль.");
                        OnLog?.Invoke($"[ОТКАЗ] {ip} — ошибка входа ({login}).");
                        return;
                    }

                    if (_bans.TryGetValue(login, out DateTime unbanTime) && DateTime.Now < unbanTime)
                    {
                        int sec = (int)(unbanTime - DateTime.Now).TotalSeconds + 1;
                        await writer.WriteLineAsync($"BAN: Лимит исчерпан. Повторите через {sec} сек.");
                        OnLog?.Invoke($"[ОТКАЗ] {login} ({ip}) — временная блокировка.");
                        return;
                    }

                    await writer.WriteLineAsync($"OK: Добро пожаловать, {login}!");
                    OnLog?.Invoke($"[ВХОД] {login} ({ip}) в {startTime:HH:mm:ss}");

                    int count = 0;
                    while (true)
                    {
                        string? query = await reader.ReadLineAsync();
                        if (string.IsNullOrEmpty(query) || query.Equals("EXIT", StringComparison.OrdinalIgnoreCase))
                            break;

                        if (count >= _maxRequests)
                        {
                            _bans[login] = DateTime.Now.AddMinutes(1);
                            await writer.WriteLineAsync("LIMIT: Достигнут лимит запросов. Следующая сессия через 1 минуту.");
                            OnLog?.Invoke($"[ЛИМИТ] {login} заблокирован на 1 минуту.");
                            break;
                        }

                        string answer = _rates.TryGetValue(query.Trim(), out string? rate)
                            ? rate
                            : "Неизвестная пара валют.";

                        count++;
                        history.Add($"{query} ({answer})");
                        await writer.WriteLineAsync(answer);
                    }
                }
                catch { }
                finally
                {
                    _activeClients--;
                    string logHistory = history.Count > 0 ? string.Join(", ", history) : "нет";
                    OnLog?.Invoke($"[ВЫХОД] {login} ({ip}) | Вход: {startTime:HH:mm:ss}, Выход: {DateTime.Now:HH:mm:ss} | Запросы: {logHistory}");
                }
            }
        }
    }

    public class CurrencyClient
    {
        private TcpClient? _client;
        private StreamReader? _reader;
        private StreamWriter? _writer;

        public event Action<string>? OnMessage;
        public event Action<string>? OnError;
        public bool IsConnected => _client?.Connected ?? false;

        public async Task<bool> ConnectAsync(string host, int port, string login, string pass)
        {
            try
            {
                _client = new TcpClient();
                await _client.ConnectAsync(host, port);
                var stream = _client.GetStream();
                _reader = new StreamReader(stream, Encoding.UTF8);
                _writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

                await _writer.WriteLineAsync(login);
                await _writer.WriteLineAsync(pass);

                string answer = await _reader.ReadLineAsync() ?? "";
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

        public async Task SendRequestAsync(string query)
        {
            if (_writer == null || _reader == null || !IsConnected) return;

            try
            {
                await _writer.WriteLineAsync(query);
                string answer = await _reader.ReadLineAsync() ?? "";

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
            if (_writer != null && IsConnected)
                await _writer.WriteLineAsync("EXIT");
            Close();
        }
        private void Close()
        {
            _reader?.Close();
            _writer?.Close();
            _client?.Close();
        }
    }
}