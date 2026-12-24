using System.Net;

namespace MiniHttpServer.Framework.Results;

public interface IHttpResult
{
    byte[] Execute(HttpListenerContext context);
}
