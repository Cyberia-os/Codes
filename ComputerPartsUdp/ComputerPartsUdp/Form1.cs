using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace ComputerPartsUdp
{
    public partial class Form1 : Form
    {
        UdpClient server;
        Thread listenThread;
        bool isWorking = false;

        int maxClients = 3; 
        int maxRequests = 10; 

        //прайс-лист
        Dictionary<string, int> parts = new Dictionary<string, int>()
        {
            { "процессор", 25000 },
            { "видеокарта", 55000 },
            { "оперативная память", 7500 },
            { "материнская плата", 14000 },
            { "ssd", 6000 },
            { "блок питания", 8000 }
        };

        //храним время последней активности каждого клиента
        Dictionary<string, DateTime> lastActive = new Dictionary<string, DateTime>();
        //храним список времени всех запросов каждого клиента
        Dictionary<string, List<DateTime>> clientHistory = new Dictionary<string, List<DateTime>>();

        public Form1()
        {
            InitializeComponent();
        }

        //Запустить
        private void button1_Click(object sender, EventArgs e)
        {
            server = new UdpClient(8080);
            isWorking = true;
            timer1.Start();

            button1.Enabled = false;
            button2.Enabled = true;

            AddLog("Сервер запущен (порт 8080)");

            listenThread = new Thread(ListenClients);
            listenThread.IsBackground = true;
            listenThread.Start();
        }

        //Остановить
        private void button2_Click(object sender, EventArgs e)
        {
            StopAll();
        }

        void StopAll()
        {
            isWorking = false;
            timer1.Stop();
            if (server != null)
            {
                server.Close();
            }

            lastActive.Clear();
            clientHistory.Clear();
            UpdateList();

            button1.Enabled = true;
            button2.Enabled = false;
            AddLog("Сервер остановлен");
        }

        //основной цикл приема сообщений
        void ListenClients()
        {
            while (isWorking)
            {
                try
                {
                    IPEndPoint clientEp = new IPEndPoint(IPAddress.Any, 0);
                    byte[] data = server.Receive(ref clientEp);
                    string msg = Encoding.UTF8.GetString(data).ToLower().Trim();
                    string clientIp = clientEp.ToString();

                    string answer = GetAnswer(clientIp, msg);

                    byte[] answerBytes = Encoding.UTF8.GetBytes(answer);
                    server.Send(answerBytes, answerBytes.Length, clientEp);
                }
                catch
                {
                    break;
                }
            }
        }

        string GetAnswer(string clientIp, string msg)
        {
            if (msg == "exit")
            {
                if (lastActive.ContainsKey(clientIp))
                {
                    lastActive.Remove(clientIp);
                    clientHistory.Remove(clientIp);
                    UpdateList();
                    AddLog("Клиент отключился: " + clientIp);
                }
                return "Отключено";
            }

            if (!lastActive.ContainsKey(clientIp))
            {
                if (lastActive.Count >= maxClients)
                {
                    AddLog("Отказ в подключении (нет мест): " + clientIp);
                    return "Сервер переполнен, попробуйте позже";
                }

                lastActive.Add(clientIp, DateTime.Now);
                clientHistory.Add(clientIp, new List<DateTime>());
                UpdateList();
                AddLog("Подключился клиент: " + clientIp);
            }

            lastActive[clientIp] = DateTime.Now;

            if (msg == "connect")
            {
                return "Подключено! Доступно: процессор, видеокарта, оперативная память, материнская плата, ssd, блок питания";
            }

            // проверяем сколько запросов было за последний час
            List<DateTime> times = clientHistory[clientIp];
            for (int i = times.Count - 1; i >= 0; i--)
            {
                if ((DateTime.Now - times[i]).TotalHours >= 1)
                {
                    times.RemoveAt(i);
                }
            }

            if (times.Count >= maxRequests)
            {
                AddLog("Превышен лимит запросов: " + clientIp);
                return "Ошибка: лимит 10 запросов в час исчерпан";
            }

            times.Add(DateTime.Now);
            AddLog("Запрос от " + clientIp + ": " + msg);

            if (parts.ContainsKey(msg))
            {
                return "Цена на " + msg + " = " + parts[msg] + " руб.";
            }
            else
            {
                return "Такой запчасти нет в базе";
            }
        }

        // таймер проверяет неактивных клиентов (10 минут)
        private void timer1_Tick(object sender, EventArgs e)
        {
            List<string> oldClients = new List<string>();

            foreach (var item in lastActive)
            {
                if ((DateTime.Now - item.Value).TotalMinutes >= 10)
                {
                    oldClients.Add(item.Key);
                }
            }

            for (int i = 0; i < oldClients.Count; i++)
            {
                string ip = oldClients[i];
                lastActive.Remove(ip);
                clientHistory.Remove(ip);
                AddLog("Клиент удален за неактивность (10 мин): " + ip);
            }

            if (oldClients.Count > 0)
            {
                UpdateList();
            }
        }

        void UpdateList()
        {
            // так как поток фоновый, обновляем интерфейс через Invoke
            Invoke(new Action(() =>
            {
                listBox1.Items.Clear();
                foreach (var ip in lastActive.Keys)
                {
                    listBox1.Items.Add(ip);
                }
            }));
        }

        void AddLog(string text)
        {
            string line = DateTime.Now.ToString("HH:mm:ss") + " - " + text;
            File.AppendAllText("log.txt", line + "\r\n");

            Invoke(new Action(() =>
            {
                textBox1.AppendText(line + "\r\n");
            }));
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopAll();
        }
    }
}
