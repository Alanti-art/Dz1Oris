using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace MiniHttpServer.Framework.Results
{
    public interface IHttpResult
    {
        byte[] Execute(HttpListenerContext context);

    }
}
