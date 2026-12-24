namespace MiniHttpServer.Framework.Attributes;

public class HttpController : Attribute
{
    public string Route { get; init; }

    public HttpController(string route)
    {
        Route = route;
    }
}
