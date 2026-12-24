using MiniHttpServer.Framework.Results;
using System.Net;

namespace MiniHttpServer.Framework.Controllers
{
    public class BaseController
    {
        protected HttpListenerContext Context { get; private set; }

        internal void SetContext(HttpListenerContext context)
        {
            Context = context;
        }

        protected IHttpResult Json(object obj) => new JsonResult(obj);
        protected IHttpResult Html(string html) => new HtmlResult(html);
    }
}