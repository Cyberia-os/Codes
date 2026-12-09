using System;
using System.IO;
using System.Net;
using System.Net.Mail;

namespace SMTP_Task
{
    class Program
    {
        static void Main(string[] args)
        {
            string smtpServer = "smtp.yandex.ru"; 
            int port = 587;
            string senderEmail = "@yandex.ru"; //ввести свою почту
            string senderPassword = ""; // пароль
            string recipientEmail = "recipient@example.com"; //адрес получателя

            string filePath = "report.txt";

            File.WriteAllText(filePath, "Этот файл создан программно в рамках задания по SMTP.");
            SmtpClient client = new SmtpClient(smtpServer, port);
            client.EnableSsl = true;
            client.Credentials = new NetworkCredential(senderEmail, senderPassword);

            MailMessage message = new MailMessage();
            message.From = new MailAddress(senderEmail, "Студент");
            message.To.Add(new MailAddress(recipientEmail));
            message.Subject = "Практическая работа по SMTP";

            message.Body = @"
                <h2>Привет!</h2>
                <p>Это письмо отправлено из C# приложения.</p>
                <p>Мои навыки:</p>
                <ul>
                    <li>Работа с SmtpClient</li>
                    <li>HTML-верстка в письме</li>
                    <li>Отправка вложений</li>
                </ul>";
            message.IsBodyHtml = true;

            Attachment attachment = new Attachment(filePath);
            message.Attachments.Add(attachment);

            try
            {
                client.Send(message);
                Console.WriteLine("Письмо успешно отправлено!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка при отправке: " + ex.Message);
            }
            finally
            {
                attachment.Dispose();
                message.Dispose();
            }
        }
    }
}
