using System.Net;
using System.Text;
using System.Text.Json;

namespace MiniHttpServer.Framework.Results;

public class JsonResult : IHttpResult
{
    private readonly object _data;
    private readonly int _statusCode;

    public JsonResult(object data, int statusCode = 200)
    {
        _data = data;
        _statusCode = statusCode;
    }

    public byte[] Execute(HttpListenerContext context)
    {
        var json = JsonSerializer.Serialize(_data);
        context.Response.ContentType = "application/json; charset=utf-8";
        context.Response.StatusCode = _statusCode;
        return Encoding.UTF8.GetBytes(json);
    }
}
