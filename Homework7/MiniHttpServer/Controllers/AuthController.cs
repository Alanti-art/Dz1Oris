using System.Net;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Controllers;

[HttpController("auth")]
public class AuthController : BaseController
{
    [GET("login")]
    public IHttpResult LoginPage()
    {
        string html = File.ReadAllText(
            Path.Combine(AppContext.BaseDirectory, "static", "SteamLog.html"));
        return Html(html);
    }

    [POST("login")]
    public IHttpResult Login([FormData] string login, [FormData] string password)
    {
        Console.WriteLine($"Получен login: {login}; пароль {password}.");

        const string testLogin = "student";
        const string testPassword = "test123";

        if (login != testLogin || password != testPassword)
        {
            return new JsonResult(new
            {
                Success = false,
                Message = "Неверный логин или пароль"
            }, 401);
        }

        int userId = 1;
        string sessionId = SessionService.CreateSession(userId);

        var cookie = new Cookie("sessionId", sessionId, "/")
        {
            HttpOnly = true,
            Secure = Context.Request.IsSecureConnection,
            Expires = DateTime.UtcNow.AddMinutes(30)
        };

        SetCookie(cookie);

        return Json(new
        {
            Success = true,
            Message = "Вход выполнен"
        });
    }

    [GET("html")]
    public IHttpResult HtmlPage()
    {
        string html = """
            <!doctype html>
            <html lang="ru"><meta charset="utf-8"><title>Результат формы</title>
            <body>
            </body></html>
            """;

        return Html(html);
    }

    [GET("json")]
    public IHttpResult Json()
    {
        var json = new { Username = "user", Password = "12345", Age = 13 };
        return Json(json);
    }

    [GET("json2")]
    public IHttpResult Json2()
    {
        var json = new { Username = "user", Age = 13 };
        return Json(json);
    }

    [POST("logout")]
    public IHttpResult Logout()
    {
        string? sessionId = Context.Request.Cookies["sessionId"]?.Value;
        SessionService.RemoveSession(sessionId);

        var cookie = new Cookie("sessionId", string.Empty, "/")
        {
            HttpOnly = true,
            Secure = Context.Request.IsSecureConnection,
            Expires = DateTime.UtcNow.AddDays(-1)
        };

        SetCookie(cookie);

        return Json(new
        {
            Success = true,
            Message = "Выход выполнен"
        });
    }
}
