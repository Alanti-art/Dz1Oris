using System.Net;
using System.Text;
using MiniHttpServer.Framework.Authentication;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Framework.Controllers;

public abstract class BaseController
{
    protected HttpListenerContext Context { get; private set; } = null!;

    protected IUserSessionService SessionService { get; private set; } = null!;

    public void Initialize(HttpListenerContext context, IUserSessionService sessionService)
    {
        Context = context;
        SessionService = sessionService;
    }

    protected IHttpResult Json(object obj) => new JsonResult(obj);

    protected IHttpResult Html(string html) => new HtmlResult(html);

    protected void SetCookie(Cookie cookie)
    {
        var header = new StringBuilder();
        header.Append(cookie.Name).Append('=').Append(cookie.Value);
        if (!string.IsNullOrEmpty(cookie.Path))
        {
            header.Append("; Path=").Append(cookie.Path);
        }
        if (!string.IsNullOrEmpty(cookie.Domain))
        {
            header.Append("; Domain=").Append(cookie.Domain);
        }
        if (cookie.Expires != DateTime.MinValue)
        {
            header.Append("; Expires=").Append(cookie.Expires.ToUniversalTime().ToString("R"));
        }
        if (cookie.Secure)
        {
            header.Append("; Secure");
        }
        if (cookie.HttpOnly)
        {
            header.Append("; HttpOnly");
        }
        Context.Response.Headers.Add("Set-Cookie", header.ToString());
    }
}
