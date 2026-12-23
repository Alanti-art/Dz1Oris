using CustomHttpServer.Framework.HttpResponses;
using CustomHttpServer.Framework.HttpResponses;
using MyHttpServer.frameworks.Authentication;
using MyHttpServer.frameworks.HttpResponses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace MyHttpServer.frameworks
{
    public class ControllerBase
    {
        protected HttpListenerContext Context { get; private set; }
        protected IUserSessionService SessionService
        { get; private set; } = null!;


        internal void Initialize(HttpListenerContext context, IUserSessionService sessionService)
        {
            Context = context;
            SessionService = sessionService;
        }
       


        protected IHttpResponseTypeResult Json(object obj) => new JsonResult(obj);
        protected IHttpResponseTypeResult Html(string html) => new HtmlResult(html);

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
}
