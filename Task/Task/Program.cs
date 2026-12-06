using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine("Выберите режим работы:");
        Console.WriteLine("1 - Задание 1: Получатель (Unicast)");
        Console.WriteLine("2 - Задание 1: Отправитель (Unicast)");
        Console.WriteLine("3 - Задание 2: Сервер (Broadcast)");
        Console.WriteLine("4 - Задание 2: Клиент (Broadcast)");
        Console.WriteLine("5 - Задание 3: Отправитель (Multicast)");
        Console.WriteLine("6 - Задание 3: Получатель (Multicast)");
        Console.WriteLine("7 - Задание 3: Посторонний (Multicast)");
        Console.Write("\nВаш выбор: ");

        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1": Task1Receiver();
                break;
            case "2": Task1Sender(); 
                break;
            case "3": Task2Server();
                break;
            case "4": Task2Client();
                break;
            case "5": Task3Sender();
                break;
            case "6": Task3Subscriber();
                break;
            case "7": Task3Spy();
                break;
            default: Console.WriteLine("Неверный выбор.");
                break;
        }
    }

    // Задание 1: Unicast

    static void Task1Receiver()
    {
        using var udp = new UdpClient(7000);
        Console.WriteLine("Сервер слушает порт 7000...");
        IPEndPoint remote = new IPEndPoint(IPAddress.Any, 0);
        // Принимаем одно сообщение
        byte[] data = udp.Receive(ref remote);
        string message = Encoding.UTF8.GetString(data);
        Console.WriteLine($"Получено от {remote}: {message}");
        byte[] reply = Encoding.UTF8.GetBytes("Сообщение получено.");
        udp.Send(reply, reply.Length, remote);
    }

    static void Task1Sender()
    {
        // Создаём UdpClient без привязки (порт выберется автоматически)
        using var udp = new UdpClient();
        udp.Client.ReceiveTimeout = 5000;

        // Адрес получателя (локальный компьютер, порт 7000)
        IPEndPoint server = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 7000);
        byte[] data = Encoding.UTF8.GetBytes("Привет!");
        udp.Send(data, data.Length, server);

        try
        {
            IPEndPoint remote = new IPEndPoint(IPAddress.Any, 0);
            byte[] reply = udp.Receive(ref remote);
            Console.WriteLine($"Ответ сервера: {Encoding.UTF8.GetString(reply)}");
        }
        catch (SocketException)
        {
            Console.WriteLine("Сервер не ответил.");
        }
    }

    // Задание 2: Broadcast
    static void Task2Server()
    {
        using var udp = new UdpClient(7100);
        Console.WriteLine("Сервер ждёт запросы на порту 7100...");

        while (true)
        {
            // Принимаем широковещательный запрос от клиента
            IPEndPoint client = new IPEndPoint(IPAddress.Any, 0);
            byte[] data = udp.Receive(ref client);
            string text = Encoding.UTF8.GetString(data);

            if (text == "ГДЕ_СЕРВЕР?")
            {
                Console.WriteLine($"Получен запрос от {client}");
                byte[] reply = Encoding.UTF8.GetBytes("Я_СЕРВЕР");
                udp.Send(reply, reply.Length, client);
            }
        }
    }

    static void Task2Client()
    {
        using var udp = new UdpClient();
        udp.EnableBroadcast = true;
        udp.Client.ReceiveTimeout = 3000; 
        IPEndPoint broadcast = new IPEndPoint(IPAddress.Broadcast, 7100);
        byte[] data = Encoding.UTF8.GetBytes("ГДЕ_СЕРВЕР?");
        udp.Send(data, data.Length, broadcast);

        bool found = false;

        try
        {
            while (true)
            {
                IPEndPoint server = new IPEndPoint(IPAddress.Any, 0);
                byte[] reply = udp.Receive(ref server);

                if (Encoding.UTF8.GetString(reply) == "Я_СЕРВЕР")
                {
                    found = true;
                    Console.WriteLine($"Найден сервер по адресу {server.Address}!");
                }
            }
        }
        catch (SocketException)
        {
        }

        if (!found)
            Console.WriteLine("Сервер не найден.");
    }

    // Задание 3: Multicast

    static void Task3Sender()
    {
        // Отправителю не нужно вступать в группу
        using var udp = new UdpClient();
        IPEndPoint group = new IPEndPoint(IPAddress.Parse("239.1.1.1"), 7200);

        int count = 1;
        while (true)
        {
            string message = $"Привет группе! Сообщение №{count}";
            byte[] data = Encoding.UTF8.GetBytes(message);
            udp.Send(data, data.Length, group);
            Console.WriteLine($"Отправлено: {message}");

            count++;
            Thread.Sleep(2000);
        }
    }

    static void Task3Subscriber()
    {
        IPAddress groupIp = IPAddress.Parse("239.1.1.1");
        using var udp = new UdpClient();
        udp.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
        udp.Client.Bind(new IPEndPoint(IPAddress.Any, 7200));

        // Вступаем в multicast-группу
        udp.JoinMulticastGroup(groupIp);
        Console.WriteLine("Вступили в группу 239.1.1.1. Ожидание сообщений...");

        try
        {
            while (true)
            {
                IPEndPoint remote = new IPEndPoint(IPAddress.Any, 0);
                byte[] data = udp.Receive(ref remote);
                Console.WriteLine($"[Multicast] {Encoding.UTF8.GetString(data)}");
            }
        }
        finally
        {
            udp.DropMulticastGroup(groupIp);
        }
    }

    static void Task3Spy()
    {
        // Привязываемся к тому же порту 7200, но в группу не вступаем
        using var udp = new UdpClient();
        udp.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
        udp.Client.Bind(new IPEndPoint(IPAddress.Any, 7200));

        Console.WriteLine("Ожидаю...");

        while (true)
        {
            IPEndPoint remote = new IPEndPoint(IPAddress.Any, 0);
            byte[] data = udp.Receive(ref remote);
            Console.WriteLine($"[Spy] {Encoding.UTF8.GetString(data)}");
        }
    }
}
