using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System.Net;

namespace MiniHttpServer.Services
{
    public class EmailService : IEmailService
    {
        public void SendTestEmail(string to)
        {
            if (to is null)
            {
                throw new ArgumentNullException(nameof(to));
            }

            string login = "Sveta22052006@yandex.ru";
            string password = "gsekdnviqkrsfvcn";

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Sveta", login));
            message.To.Add(MailboxAddress.Parse(to));
            message.Subject = "Проверка связи";

            var builder = new BodyBuilder
            {
                HtmlBody = "<h2>Hello World!</h2>" +
                    "<p>Группа: 11-541</p>" +
                    "<p>ФИО: Лахнова Светлана Александровна</p>"
            };
            builder.Attachments.Add("ServerZip.zip");
            message.Body = builder.ToMessageBody();

            using var client = new SmtpClient();
            client.Connect("smtp.yandex.ru", 465, SecureSocketOptions.SslOnConnect);
            client.Authenticate(login, password);
            client.Send(message);
            client.Disconnect(true);
            Console.WriteLine($"Письмо отправлено на {to}");
        }

        public void SendSteamCards(string to, string hero, IEnumerable<string> cards)
        {
            var from = new System.Net.Mail.MailAddress("Sveta22052006@yandex.ru", "Sveta");
            var toAddress = new System.Net.Mail.MailAddress(to);
            var message = new System.Net.Mail.MailMessage(from, toAddress)
            {
                Subject = $"Сегодня в Steam с персонажем {hero}",
                IsBodyHtml = true
            };

            string bodyItem = string.Concat(cards);
            message.Body = $"<h2>Список товаров для персонажа {hero}</h2><div>{bodyItem}</div>";

            using var smtp = new System.Net.Mail.SmtpClient("smtp.yandex.ru", 587)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential("Sveta22052006@yandex.ru", "gsekdnviqkrsfvcn")
            };
            smtp.Send(message);
            Console.WriteLine($"Отправлено на: {to}");
        }
    }
}
