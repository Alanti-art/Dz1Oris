using MiniHttpServer.Framework;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using System;
using System.IO;
namespace MiniHttpServer.Controllers
{
    [HttpController("auth")]
    public class AuthController : BaseController
    {
        [GET("login")]
        public string login()
        {
            return File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "static", "login.html"));
        }

        [POST("login")]
        public void login([FormData] string login, [FormData] string password)
        {
            Console.WriteLine($"Получен login: {login}; пароль {password}.");
        }

        [GET("html")]
        public IHttpResult Html()
        {
            string html = """
                <!doctype html>
                <html lang="ru"><meta charset="utf-8"><title>Результат формы</title>
                <body>
                </body></html>
                """;

            return Html(html);
        }

        [GET("json")]
        public IHttpResult Json()
        {
            var json = new { Username = "user", Password = "12345", Age = 13 };

            return Json(json);
        }

        [GET("json2")]
        public IHttpResult Json2()
        {
            var json = new { Username = "user", Age = 13 };   
            return Json(json);
        }
    }
}