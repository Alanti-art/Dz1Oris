using System.Net;
using System.Net.Mail;
using HtmlAgilityPack;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;

namespace MiniHttpServer.Controllers;

[HttpController("steam")]
public class SteamController : BaseController
{
    private List<string>? _cards;

    public List<string>? HttpWeb(string hero)
    {
        var html = $"https://steamcommunity.com/market/search?category_Hero=npc_dota_hero_{hero}&appid=570";
        var web = new HtmlWeb();
        var htmlDoc = web.Load(html);

        var bigNode = htmlDoc.DocumentNode.SelectSingleNode("//*[@id='CommunityTemplate']/div/div/div/div[1]/div[2]/div[2]/div[2]/div[2]/div/div[2]/div");
        Console.WriteLine($"Steam: {web.StatusCode}");
        if (bigNode == null)
        {
            return null;
        }

        _cards = new List<string>();
        foreach (var nodes in bigNode.ChildNodes)
        {
            if (nodes.Name != "a")
            {
                continue;
            }

            string itemUrl = nodes.GetAttributeValue("href", "");
            var name = nodes.SelectSingleNode(".//div[1]/div[2]/span[1]")?.InnerText.Trim();
            var count = nodes.SelectSingleNode(".//div[3]/span/span")?.InnerText.Trim();
            var cost = nodes.SelectSingleNode(".//div[3]/div/span")?.InnerText.Trim();
            _cards.Add($"- ссылка {itemUrl}, название карточки {name}, в наличии {count}, цена {cost}");
        }

        return _cards;
    }

    [GET("send")]
    public void Send(string to, string hero)
    {
        _cards = HttpWeb(hero) ?? new List<string> { "по данному персонажу не нашлось товаров" };

        var from = new MailAddress("Sveta22052006@yandex.ru", "Sveta");
        var toAddress = new MailAddress(to);
        var message = new MailMessage(from, toAddress)
        {
            Subject = $"Сегодня в Steam с персонажем {hero}",
            IsBodyHtml = true
        };

        string bodyItem = string.Concat(_cards);
        message.Body = $"<h2>Список товаров для персонажа {hero}</h2><div>{bodyItem}</div>";

        using var smtp = new SmtpClient("smtp.yandex.ru", 587)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential("Sveta22052006@yandex.ru", "gsekdnviqkrsfvcn")
        };
        smtp.Send(message);
        Console.WriteLine($"Отправлено на: {to}");
    }
}
