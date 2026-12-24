using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace MiniHttpServer.Framework.Handlers
{
    abstract class RequestHandler
    {
        public RequestHandler Successor { get; set; }

        public abstract Task HandleRequest(HttpListenerContext context);
    }
}








 