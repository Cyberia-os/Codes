using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;

namespace PartsClient
{
    public partial class Form1 : Form
    {
        UdpClient client;
        IPEndPoint serverEp;
        bool connected = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                client = new UdpClient();
                client.Client.ReceiveTimeout = 2000;
                serverEp = new IPEndPoint(IPAddress.Parse(textBox1.Text), int.Parse(textBox2.Text));

                string res = SendToServer("connect");
                textBox4.AppendText("Сервер: " + res + "\r\n");

                if (res.StartsWith("Подключено"))
                {
                    connected = true;
                    button1.Enabled = false;
                    textBox1.Enabled = false;
                    textBox2.Enabled = false;

                    button2.Enabled = true;
                    textBox3.Enabled = true;
                    button3.Enabled = true;
                }
                else
                {
                    client.Close();
                }
            }
            catch
            {
                MessageBox.Show("Проверьте правильность IP и порта");
            }
        }

        //Узнать цену
        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox3.Text.Trim() == "") return;

            string query = textBox3.Text.Trim();
            textBox4.AppendText("Я: " + query + "\r\n");

            string res = SendToServer(query);
            textBox4.AppendText("Сервер: " + res + "\r\n");

            textBox3.Clear();
        }

        //Отключиться
        private void button2_Click(object sender, EventArgs e)
        {
            Disconnect();
        }

        void Disconnect()
        {
            if (connected)
            {
                string res = SendToServer("exit");
                textBox4.AppendText("Сервер: " + res + "\r\n");
            }

            connected = false;
            if (client != null)
            {
                client.Close();
            }

            button1.Enabled = true;
            textBox1.Enabled = true;
            textBox2.Enabled = true;

            button2.Enabled = false;
            textBox3.Enabled = false;
            button3.Enabled = false;
        }

        string SendToServer(string msg)
        {
            try
            {
                byte[] data = Encoding.UTF8.GetBytes(msg);
                client.Send(data, data.Length, serverEp);

                IPEndPoint remote = new IPEndPoint(IPAddress.Any, 0);
                byte[] reply = client.Receive(ref remote);
                return Encoding.UTF8.GetString(reply);
            }
            catch
            {
                return "Сервер не отвечает";
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Disconnect();
        }
    }
}
