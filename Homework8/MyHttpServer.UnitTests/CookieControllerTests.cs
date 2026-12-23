using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MyHttpServer.frameworks.core;

namespace MyHttpServer.Tests;

[TestClass]
[DoNotParallelize]
public class CookieControllerTests
{
    private string oldDirectory = "";
    private string testDirectory = "";
    private HttpServer server = null!;
    private HttpClient client = null!;
    private int port;

    [TestInitialize]
    public void SetUp()
    {
        oldDirectory = Environment.CurrentDirectory;
        testDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(Path.Combine(testDirectory, "static"));
        Environment.CurrentDirectory = testDirectory;

        port = GetFreePort();
        File.WriteAllText("settings.json", $"{{\"Host\":\"127.0.0.1\",\"Port\":\"{port}\",\"Path\":\"\"}}");
        File.WriteAllText(Path.Combine("static", "404.html"), "Not found");

        server = new HttpServer();
        server.ServerStart();
        client = new HttpClient(new HttpClientHandler { UseCookies = false })
        {
            BaseAddress = CreateBaseAddress(),
            Timeout = TimeSpan.FromSeconds(4)
        };
    }

    [TestCleanup]
    public void CleanUp()
    {
        client.Dispose();
        server.ServerStop();
        Environment.CurrentDirectory = oldDirectory;
        Directory.Delete(testDirectory, true);
    }

    [TestMethod]
    public async Task SetCookie_ReturnsHtmlAndSetsHttpOnlyCookieWithExpiry()
    {
        using HttpResponseMessage response = await client.GetAsync("cookie/set");
        string body = await response.Content.ReadAsStringAsync();

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        Assert.AreEqual("text/html", response.Content.Headers.ContentType?.MediaType);
        StringAssert.Contains(body, "Cookie установлена");

        string setCookie = GetSingleSetCookie(response);
        StringAssert.StartsWith(setCookie, "testCookie=HelloWorld");

        string lower = setCookie.ToLowerInvariant();
        StringAssert.Contains(lower, "path=/");
        StringAssert.Contains(lower, "httponly");
        StringAssert.Contains(lower, "expires=");
    }

    [TestMethod]
    public async Task GetCookie_WithoutCookie_ReturnsNullValue()
    {
        using HttpResponseMessage response = await client.GetAsync("cookie/get");
        string body = await response.Content.ReadAsStringAsync();

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        Assert.AreEqual("application/json", response.Content.Headers.ContentType?.MediaType);
        Assert.AreEqual("""{"Value":null}""", body);
    }

    [TestMethod]
    public async Task GetCookie_WithRequestCookie_ReturnsValue()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "cookie/get");
        request.Headers.Add("Cookie", "other=1; testCookie=HelloWorld");

        using HttpResponseMessage response = await client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        Assert.AreEqual("""{"Value":"HelloWorld"}""", body);
    }

    [TestMethod]
    public async Task SetThenGetCookie_WithCookieContainer_ReturnsStoredValue()
    {
        using var handler = new HttpClientHandler { UseCookies = true, CookieContainer = new CookieContainer() };
        using var browser = new HttpClient(handler) { BaseAddress = CreateBaseAddress(), Timeout = TimeSpan.FromSeconds(4) };

        using HttpResponseMessage setResponse = await browser.GetAsync("cookie/set");
        Assert.AreEqual(HttpStatusCode.OK, setResponse.StatusCode);

        using HttpResponseMessage getResponse = await browser.GetAsync("cookie/get");
        string body = await getResponse.Content.ReadAsStringAsync();

        Assert.AreEqual(HttpStatusCode.OK, getResponse.StatusCode);
        Assert.AreEqual("""{"Value":"HelloWorld"}""", body);
    }

    [TestMethod]
    public async Task DeleteCookie_ReturnsHtmlAndExpiresCookie()
    {
        using HttpResponseMessage response = await client.GetAsync("cookie/delete");
        string body = await response.Content.ReadAsStringAsync();

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        Assert.AreEqual("text/html", response.Content.Headers.ContentType?.MediaType);
        StringAssert.Contains(body, "Cookie удалена");

        string setCookie = GetSingleSetCookie(response);
        StringAssert.StartsWith(setCookie, "testCookie=;");

        string lower = setCookie.ToLowerInvariant();
        StringAssert.Contains(lower, "expires=");
        StringAssert.Contains(lower, "path=/");
    }

    [TestMethod]
    public async Task DeleteCookie_RemovesCookieFromClient()
    {
        using var handler = new HttpClientHandler { UseCookies = true, CookieContainer = new CookieContainer() };
        using var browser = new HttpClient(handler) { BaseAddress = CreateBaseAddress(), Timeout = TimeSpan.FromSeconds(4) };

        using (HttpResponseMessage setResponse = await browser.GetAsync("cookie/set"))
        {
            Assert.AreEqual(HttpStatusCode.OK, setResponse.StatusCode);
        }

        Assert.IsNotNull(handler.CookieContainer.GetCookies(CreateBaseAddress())["testCookie"]);

        using (HttpResponseMessage deleteResponse = await browser.GetAsync("cookie/delete"))
        {
            Assert.AreEqual(HttpStatusCode.OK, deleteResponse.StatusCode);
        }

        Assert.IsNull(handler.CookieContainer.GetCookies(CreateBaseAddress())["testCookie"]);

        using HttpResponseMessage getResponse = await browser.GetAsync("cookie/get");
        string body = await getResponse.Content.ReadAsStringAsync();

        Assert.AreEqual(HttpStatusCode.OK, getResponse.StatusCode);
        Assert.AreEqual("""{"Value":null}""", body);
    }

    private Uri CreateBaseAddress()
    {
        return new Uri($"http://127.0.0.1:{port}/");
    }

    private static string GetSingleSetCookie(HttpResponseMessage response)
    {
        Assert.IsTrue(response.Headers.TryGetValues("Set-Cookie", out IEnumerable<string>? values));
        string setCookie = values!.Single();
        return setCookie;
    }

    private static int GetFreePort()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        return ((IPEndPoint)listener.LocalEndpoint).Port;
    }
}
