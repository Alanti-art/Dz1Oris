using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.HtmlTemplating;
using MiniHttpServer.ORM;
using UserModel = MiniHttpServer.Models.User;

namespace MiniHttpServer.Controllers;

[HttpController("user")]
public sealed class UserController : BaseController
{
    private static readonly string connectionString =
        "Server=localhost,1433;Database=OrisDb;User Id=sa;Password=*Sveta22052006*;Encrypt=True;TrustServerCertificate=True;";

    [GET("list")]
    public IHttpResult List()
    {
        var orm = new OrmContext(connectionString);
        var users = orm.GetAllAsync<UserModel>("Users").Result;

        var renderer = new HtmlTemplateRenderer();
        string template = File.ReadAllText(
            Path.Combine(AppContext.BaseDirectory, "Templates", "User", "List.html"));
        string result = renderer.RenderFromString(template, new { users });

        return Html(result);
    }

    [GET("delete")]
    public IHttpResult Delete(int id)
    {
        var orm = new OrmContext(connectionString);
        int countOfDel = orm.DeleteAsync("Users", id).Result;
        return Json(countOfDel);
    }

    [GET("update")]
    public IHttpResult Update(int id, string name, string email, int age)
    {
        var user = new UserModel(id, name, email, age);
        var orm = new OrmContext(connectionString);
        int countOfUp = orm.UpdateAsync("Users", id, user).Result;
        return Json(countOfUp);
    }

    [GET("insert")]
    public IHttpResult Insert(int id, string name, string email, int age)
    {
        var user = new UserModel(id, name, email, age);
        var orm = new OrmContext(connectionString);
        int countOfIns = orm.InsertAsync("Users", user).Result;
        return Json(countOfIns);
    }

    [GET("profile")]
    [Authorize]
    public IHttpResult Profile()
    {
        string html = """
            <html lang="ru"><meta charset="utf-8"><h1>Личный кабинет</h1>
            <h1>Личный кабинет</h1>
            <form method="post" action="/auth/logout">
                <button type="submit">Выйти</button>
            </form>
            """;

        return Html(html);
    }
}
