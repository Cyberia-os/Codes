using System;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private readonly SimpleTcpService _net1 = new SimpleTcpService();
        private readonly SimpleTcpService _net2 = new SimpleTcpService();

        public Form1()
        {
            InitializeComponent();
            _net1.Log += m => WriteLog(lstLog1, m);
            _net2.Log += m => WriteLog(lstLog2, m);
        }

        private void WriteLog(ListBox box, string text)
        {
            if (InvokeRequired)
                BeginInvoke((Action)(() => box.Items.Add(text)));
            else
                box.Items.Add(text);
        }

        private void btnSrv1_Click(object sender, EventArgs e)
        {
            btnSrv1.Enabled = false;
            _net1.StartServer(txtIp1.Text, int.Parse(txtPort1.Text), (req, ip) =>
            {
                WriteLog(lstLog1, $"В {DateTime.Now:HH:mm:ss} от [{ip}] получена строка: {req}");
                return "Привет, клиент!";
            });
        }

        private void btnCli1_Click(object sender, EventArgs e)
        {
            _net1.SendRequest(txtIp1.Text, int.Parse(txtPort1.Text), "Привет, сервер!",
                (reply, ip) => WriteLog(lstLog1, $"В {DateTime.Now:HH:mm:ss} от [{ip}] получена строка: {reply}"));
        }

        private void btnSrv2_Click(object sender, EventArgs e)
        {
            btnSrv2.Enabled = false;
            _net2.StartServer(txtIp2.Text, int.Parse(txtPort2.Text), (req, ip) =>
            {
                string ans = req == "date" ? DateTime.Now.ToShortDateString() : DateTime.Now.ToLongTimeString();
                WriteLog(lstLog2, $"Запрос '{req}' -> ответ '{ans}'");
                return ans;
            });
        }

        private void btnDate2_Click(object sender, EventArgs e)
        {
            _net2.SendRequest(txtIp2.Text, int.Parse(txtPort2.Text), "date",
                (ans, _) => WriteLog(lstLog2, $"Дата: {ans}"));
        }

        private void btnTime2_Click(object sender, EventArgs e)
        {
            _net2.SendRequest(txtIp2.Text, int.Parse(txtPort2.Text), "time",
                (ans, _) => WriteLog(lstLog2, $"Время: {ans}"));
        }

        private void btnOpenServer_Click(object sender, EventArgs e)
        {
            new ChatWindow(true).Show();
        }

        private void btnOpenClient_Click(object sender, EventArgs e)
        {
            new ChatWindow(false).Show();
        }
    }

    public class SimpleTcpService
    {
        public event Action<string> Log;

        public void StartServer(string ip, int port, Func<string, string, string> handleRequest)
        {
            Task.Run(() =>
            {
                try
                {
                    Socket listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                    listener.Bind(new IPEndPoint(IPAddress.Parse(ip), port));
                    listener.Listen(5);
                    Log?.Invoke($"Сервер запущен ({ip}:{port})...");

                    while (true)
                    {
                        using (Socket client = listener.Accept())
                        {
                            byte[] buf = new byte[1024];
                            int len = client.Receive(buf);
                            string req = Encoding.UTF8.GetString(buf, 0, len);
                            string clientIp = ((IPEndPoint)client.RemoteEndPoint).Address.ToString();

                            string reply = handleRequest(req, clientIp);
                            client.Send(Encoding.UTF8.GetBytes(reply));
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log?.Invoke($"Ошибка сервера: {ex.Message}");
                }
            });
        }

        public void SendRequest(string ip, int port, string message, Action<string, string> onReply)
        {
            Task.Run(() =>
            {
                try
                {
                    using (Socket sock = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp))
                    {
                        sock.Connect(new IPEndPoint(IPAddress.Parse(ip), port));
                        sock.Send(Encoding.UTF8.GetBytes(message));

                        byte[] buf = new byte[1024];
                        int len = sock.Receive(buf);
                        string reply = Encoding.UTF8.GetString(buf, 0, len);
                        string serverIp = ((IPEndPoint)sock.RemoteEndPoint).Address.ToString();

                        onReply(reply, serverIp);
                    }
                }
                catch (Exception ex)
                {
                    Log?.Invoke($"Ошибка клиента: {ex.Message}");
                }
            });
        }
    }

    public class ChatEngine
    {
        private Socket _listener;
        private Socket _conn;
        private readonly Random _rnd = new Random();
        private int _botCount = 0;
        private readonly string[] _phrases = new string[]
        {
            "Привет!",
            "Как дела?",
            "Сокеты работают!",
            "Отличная погода.",
            "Bye"
        };

        public bool IsComputer { get; set; }
        public bool IsConnected => _conn != null && _conn.Connected;

        public event Action<string> MessageLogged;
        public event Action<bool> StateChanged;

        public void StartServer(string ip, int port)
        {
            Task.Run(() =>
            {
                try
                {
                    _listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                    _listener.Bind(new IPEndPoint(IPAddress.Parse(ip), port));
                    _listener.Listen(1);
                    MessageLogged?.Invoke($"Ожидание клиента на {ip}:{port}...");

                    _conn = _listener.Accept();
                    _listener.Close();
                    _botCount = 0;

                    MessageLogged?.Invoke("Клиент подключился!");
                    StateChanged?.Invoke(true);
                    ReceiveLoop();
                }
                catch (Exception ex)
                {
                    MessageLogged?.Invoke($"Ошибка: {ex.Message}");
                    Close();
                }
            });
        }

        public void Connect(string ip, int port)
        {
            Task.Run(() =>
            {
                try
                {
                    _conn = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                    _conn.Connect(new IPEndPoint(IPAddress.Parse(ip), port));
                    _botCount = 0;

                    MessageLogged?.Invoke($"Подключено к {ip}:{port}");
                    StateChanged?.Invoke(true);

                    if (IsComputer)
                    {
                        Thread.Sleep(600);
                        Send(NextBotPhrase());
                    }
                    ReceiveLoop();
                }
                catch (Exception ex)
                {
                    MessageLogged?.Invoke($"Ошибка: {ex.Message}");
                    Close();
                }
            });
        }

        public void Send(string text)
        {
            if (!IsConnected || string.IsNullOrWhiteSpace(text))
                return;

            try
            {
                _conn.Send(Encoding.UTF8.GetBytes(text));
                MessageLogged?.Invoke($"Вы: {text}");
                if (text.Trim().Equals("Bye", StringComparison.OrdinalIgnoreCase))
                {
                    MessageLogged?.Invoke("Вы попрощались. Связь закрыта.");
                    Close();
                }
            }
            catch
            {
                Close();
            }
        }

        private void ReceiveLoop()
        {
            byte[] buf = new byte[1024];
            try
            {
                while (IsConnected)
                {
                    int len = _conn.Receive(buf);
                    if (len == 0)
                        break;

                    string msg = Encoding.UTF8.GetString(buf, 0, len);
                    MessageLogged?.Invoke($"Собеседник: {msg}");

                    if (msg.Trim().Equals("Bye", StringComparison.OrdinalIgnoreCase))
                    {
                        MessageLogged?.Invoke("Собеседник попрощался. Связь закрыта.");
                        break;
                    }
                    if (IsComputer)
                    {
                        Thread.Sleep(800);
                        Send(NextBotPhrase());
                    }
                }
            }
            catch { }
            finally
            {
                Close();
            }
        }

        private string NextBotPhrase()
        {
            _botCount++;
            if (_botCount >= 5)
                return "Bye";
            return _phrases[_rnd.Next(_phrases.Length)];
        }

        public void Close()
        {
            try
            {
                _listener?.Close();
                _conn?.Close();
            }
            catch { }

            _conn = null;
            StateChanged?.Invoke(false);
        }
    }

    public class ChatWindow : Form
    {
        private readonly ChatEngine _engine = new ChatEngine();

        public ChatWindow(bool isServer)
        {
            Text = isServer ? "Задание 3 — Сервер" : "Задание 3 — Клиент";
            ClientSize = new Size(430, 320);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            var txtIp = new TextBox { Text = "127.0.0.1", Location = new Point(12, 12), Width = 95 };
            var txtPort = new TextBox { Text = "9000", Location = new Point(115, 12), Width = 50 };
            var cmbMode = new ComboBox { Location = new Point(175, 11), Width = 105, DropDownStyle = ComboBoxStyle.DropDownList };
            var btnStart = new Button { Text = isServer ? "Запустить" : "Подсоединиться", Location = new Point(290, 10), Width = 125 };
            var lstChat = new ListBox { Location = new Point(12, 45), Size = new Size(403, 225) };
            var txtMsg = new TextBox { Location = new Point(12, 280), Width = 310, Enabled = false };
            var btnSend = new Button { Text = "Отправить", Location = new Point(330, 278), Width = 85, Enabled = false };
            cmbMode.Items.AddRange(new object[] { "Человек", "Компьютер" });
            cmbMode.SelectedIndex = 0;
            Controls.AddRange(new Control[] { txtIp, txtPort, cmbMode, btnStart, lstChat, txtMsg, btnSend });
            Action updateUi = () =>
            {
                btnStart.Enabled = !_engine.IsConnected;
                bool canType = _engine.IsConnected && !_engine.IsComputer;
                txtMsg.Enabled = canType;
                btnSend.Enabled = canType;
            };
            _engine.MessageLogged += msg => BeginInvoke((Action)(() =>
            {
                lstChat.Items.Add(msg);
                lstChat.TopIndex = lstChat.Items.Count - 1;
            }));
            _engine.StateChanged += _ => BeginInvoke(updateUi);
            cmbMode.SelectedIndexChanged += (s, e) =>
            {
                _engine.IsComputer = cmbMode.SelectedIndex == 1;
                updateUi();
            };
            btnStart.Click += (s, e) =>
            {
                _engine.IsComputer = cmbMode.SelectedIndex == 1;
                btnStart.Enabled = false;
                if (isServer)
                    _engine.StartServer(txtIp.Text, int.Parse(txtPort.Text));
                else
                    _engine.Connect(txtIp.Text, int.Parse(txtPort.Text));
            };
            btnSend.Click += (s, e) =>
            {
                _engine.Send(txtMsg.Text);
                txtMsg.Clear();
            };
            FormClosing += (s, e) => _engine.Close();
        }
    }
}