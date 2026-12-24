using MiniHttpServer.Framework.Results;
using System.Net;
using System.Text;
using System.Text.Json;

namespace MiniHttpServer.Framework.Results
{
    public class HtmlResult : IHttpResult
    {
        private readonly string _html;

        public HtmlResult(string html)
        {
            _html = html;
        }

        public byte[] Execute(HttpListenerContext context)
        {
            var json = JsonSerializer.Serialize(_html);

            context.Response.ContentType = "text/html";

            byte[] buffer = Encoding.UTF8.GetBytes(json);

            return buffer;
        }
    }
}
