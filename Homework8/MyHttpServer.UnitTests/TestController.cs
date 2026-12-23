using MyHttpServer.frameworks.Аttributes;

namespace MyHttpServer.Tests;

public class TestController
{
    [Authorize]
    public void ProtectedMethod() { }

    public void PublicMethod() { }
}
