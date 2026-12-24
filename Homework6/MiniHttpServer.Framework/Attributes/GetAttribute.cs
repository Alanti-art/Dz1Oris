namespace MiniHttpServer.Framework.Attributes;

public class GETAttribute : Attribute
{
    public string Route { get; init; }

    public GETAttribute(string route)
    {
        Route = route;
    }
}
