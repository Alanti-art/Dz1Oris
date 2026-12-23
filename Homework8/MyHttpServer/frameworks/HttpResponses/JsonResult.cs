using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MyHttpServer.frameworks.HttpResponses
{
    public class JsonResult : IHttpResponseTypeResult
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
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = _statusCode;
            byte[] buffer = Encoding.UTF8.GetBytes(json);

            return buffer;
        }

    }
}
