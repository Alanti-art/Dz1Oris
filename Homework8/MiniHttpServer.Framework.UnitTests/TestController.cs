using MiniHttpServer.Framework.Attributes;

namespace MiniHttpServer.Framework.UnitTests;

public class TestController
{
    [Authorize]
    public void ProtectedMethod() { }

    public void PublicMethod() { }
}
