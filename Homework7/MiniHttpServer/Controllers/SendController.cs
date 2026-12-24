using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;

namespace MiniHttpServer.Controllers;

[HttpController("home-work")]
public class SendController : BaseController
{
    [GET("send")]
    public void Send(string to)
    {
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
        string attachment = Path.Combine(AppContext.BaseDirectory, "ServerZip.zip");
        if (File.Exists(attachment))
        {
            builder.Attachments.Add(attachment);
        }
        message.Body = builder.ToMessageBody();

        using var client = new SmtpClient();
        client.Connect("smtp.yandex.ru", 465, SecureSocketOptions.SslOnConnect);
        client.Authenticate(login, password);
        client.Send(message);
        client.Disconnect(true);
        Console.WriteLine($"Письмо отправлено на {to}");
    }
}
