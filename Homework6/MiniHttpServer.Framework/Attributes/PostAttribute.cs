namespace MiniHttpServer.Framework.Attributes;

public class POSTAttribute : Attribute
{
    public string Route { get; init; }

    public POSTAttribute(string route)
    {
        Route = route;
    }
}
