using System.Net;
using System.Text;

namespace MiniHttpServer.Framework.Results;

public class HtmlResult : IHttpResult
{
    private readonly string _html;

    public HtmlResult(string html)
    {
        _html = html;
    }

    public byte[] Execute(HttpListenerContext context)
    {
        context.Response.ContentType = "text/html; charset=utf-8";
        return Encoding.UTF8.GetBytes(_html);
    }
}
