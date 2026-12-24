using System.Net;

namespace MiniHttpServer.Framework.Handlers
{
    public abstract class RequestHandler
    {
        public RequestHandler? Successor { get; set; }

        public abstract Task HandleRequest(HttpListenerContext context);
    }
}