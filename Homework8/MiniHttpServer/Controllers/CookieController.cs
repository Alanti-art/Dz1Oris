using System.Net;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Controllers;

[HttpController("cookie")]
public class CookieController : BaseController
{
    [GET("set")]
    public IHttpResult Set()
    {
        var cookie = new Cookie("testCookie", "HelloWorld", "/")
        {
            HttpOnly = true,
            Expires = DateTime.UtcNow.AddMinutes(30)
        };

        SetCookie(cookie);

        return Html("<html lang=\"ru\"><meta charset=\"utf-8\"><h1>Cookie установлена</h1>");
    }

    [GET("get")]
    public IHttpResult Get()
    {
        string? value = Context.Request.Cookies["testCookie"]?.Value;

        return Json(new
        {
            Value = value
        });
    }

    [GET("delete")]
    public IHttpResult Delete()
    {
        var cookie = new Cookie("testCookie", string.Empty, "/")
        {
            Expires = DateTime.UtcNow.AddDays(-1)
        };

        SetCookie(cookie);

        return Html("<html lang=\"ru\"><meta charset=\"utf-8\"><h1>Cookie удалена</h1>");
    }
}
