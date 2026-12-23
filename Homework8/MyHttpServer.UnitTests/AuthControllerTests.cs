using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MyHttpServer.frameworks.core;

namespace MyHttpServer.Tests;

[TestClass]
[DoNotParallelize]
public class AuthControllerTests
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
    public async Task Login_WithValidCredentials_ReturnsSuccessAndSetsSessionCookie()
    {
        using HttpResponseMessage response = await LoginAsync(client, "student", "test123");
        string body = await response.Content.ReadAsStringAsync();

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        Assert.AreEqual("application/json", response.Content.Headers.ContentType?.MediaType);

        using JsonDocument json = JsonDocument.Parse(body);
        Assert.IsTrue(json.RootElement.GetProperty("Success").GetBoolean());
        Assert.AreEqual("Вход выполнен", json.RootElement.GetProperty("Message").GetString());

        string sessionId = GetSessionId(response);
        Assert.AreEqual(32, sessionId.Length);

        string setCookie = GetSingleSetCookie(response);
        string lower = setCookie.ToLowerInvariant();
        StringAssert.Contains(lower, "path=/");
        StringAssert.Contains(lower, "httponly");
        StringAssert.Contains(lower, "expires=");
    }

    [DataTestMethod]
    [DataRow("student", "wrong")]
    [DataRow("wrong", "test123")]
    [DataRow("", "")]
    [DataRow("student", "")]
    [DataRow("STUDENT", "test123")]
    [DataRow("student", "TEST123")]
    public async Task Login_WithInvalidCredentials_Returns401WithoutSessionCookie(string login, string password)
    {
        using HttpResponseMessage response = await LoginAsync(client, login, password);
        string body = await response.Content.ReadAsStringAsync();

        Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.AreEqual("application/json", response.Content.Headers.ContentType?.MediaType);

        using JsonDocument json = JsonDocument.Parse(body);
        Assert.IsFalse(json.RootElement.GetProperty("Success").GetBoolean());
        Assert.AreEqual("Неверный логин или пароль", json.RootElement.GetProperty("Message").GetString());
        Assert.IsFalse(response.Headers.Contains("Set-Cookie"));
    }

    [TestMethod]
    public async Task Profile_WithoutCookie_Returns401()
    {
        using HttpResponseMessage response = await client.GetAsync("user/profile");

        Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [DataTestMethod]
    [DataRow("sessionId=deadbeef")]
    [DataRow("sessionId=")]
    [DataRow("testCookie=HelloWorld")]
    public async Task Profile_WithInvalidSessionCookie_Returns401(string cookieHeader)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "user/profile");
        request.Headers.Add("Cookie", cookieHeader);

        using HttpResponseMessage response = await client.SendAsync(request);

        Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [TestMethod]
    public async Task Login_Profile_Logout_Flow_WithCookieContainer()
    {
        using var handler = new HttpClientHandler { UseCookies = true, CookieContainer = new CookieContainer() };
        using var browser = new HttpClient(handler) { BaseAddress = CreateBaseAddress(), Timeout = TimeSpan.FromSeconds(4) };

        using (HttpResponseMessage beforeLogin = await browser.GetAsync("user/profile"))
        {
            Assert.AreEqual(HttpStatusCode.Unauthorized, beforeLogin.StatusCode);
        }

        string sessionId;
        using (HttpResponseMessage login = await LoginAsync(browser, "student", "test123"))
        {
            Assert.AreEqual(HttpStatusCode.OK, login.StatusCode);
            sessionId = GetSessionId(login);
        }

        Cookie? sessionCookie = handler.CookieContainer.GetCookies(CreateBaseAddress())["sessionId"];
        Assert.IsNotNull(sessionCookie);
        Assert.AreEqual(sessionId, sessionCookie!.Value);
        Assert.IsTrue(sessionCookie.HttpOnly);
        Assert.AreEqual("/", sessionCookie.Path);

        using (HttpResponseMessage profile = await browser.GetAsync("user/profile"))
        {
            string html = await profile.Content.ReadAsStringAsync();

            Assert.AreEqual(HttpStatusCode.OK, profile.StatusCode);
            Assert.AreEqual("text/html", profile.Content.Headers.ContentType?.MediaType);
            StringAssert.Contains(html, "Личный кабинет");
        }

        using (HttpResponseMessage logout = await browser.PostAsync("auth/logout", null))
        {
            string body = await logout.Content.ReadAsStringAsync();

            Assert.AreEqual(HttpStatusCode.OK, logout.StatusCode);

            using JsonDocument json = JsonDocument.Parse(body);
            Assert.IsTrue(json.RootElement.GetProperty("Success").GetBoolean());
            Assert.AreEqual("Выход выполнен", json.RootElement.GetProperty("Message").GetString());
        }

        Assert.IsNull(handler.CookieContainer.GetCookies(CreateBaseAddress())["sessionId"]);

        using HttpResponseMessage afterLogout = await browser.GetAsync("user/profile");
        Assert.AreEqual(HttpStatusCode.Unauthorized, afterLogout.StatusCode);
    }

    [TestMethod]
    public async Task Logout_RemovesSessionOnServer_OldCookieIsRejected()
    {
        string sessionId;
        using (HttpResponseMessage login = await LoginAsync(client, "student", "test123"))
        {
            Assert.AreEqual(HttpStatusCode.OK, login.StatusCode);
            sessionId = GetSessionId(login);
        }

        using (HttpResponseMessage profile = await GetProfileWithSessionAsync(sessionId))
        {
            Assert.AreEqual(HttpStatusCode.OK, profile.StatusCode);
        }

        using (var logoutRequest = new HttpRequestMessage(HttpMethod.Post, "auth/logout"))
        {
            logoutRequest.Headers.Add("Cookie", $"sessionId={sessionId}");

            using HttpResponseMessage logoutResponse = await client.SendAsync(logoutRequest);
            Assert.AreEqual(HttpStatusCode.OK, logoutResponse.StatusCode);

            string setCookie = GetSingleSetCookie(logoutResponse);
            StringAssert.StartsWith(setCookie, "sessionId=;");
            StringAssert.Contains(setCookie.ToLowerInvariant(), "expires=");
        }

        using HttpResponseMessage replayedProfile = await GetProfileWithSessionAsync(sessionId);
        Assert.AreEqual(HttpStatusCode.Unauthorized, replayedProfile.StatusCode);
    }

    [TestMethod]
    public async Task Logout_WithoutSession_ReturnsSuccessAndExpiresCookie()
    {
        using HttpResponseMessage response = await client.PostAsync("auth/logout", null);
        string body = await response.Content.ReadAsStringAsync();

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

        using JsonDocument json = JsonDocument.Parse(body);
        Assert.IsTrue(json.RootElement.GetProperty("Success").GetBoolean());

        string setCookie = GetSingleSetCookie(response);
        StringAssert.StartsWith(setCookie, "sessionId=;");
    }

    [TestMethod]
    public async Task Sessions_AreIndependent_LogoutOneKeepsOtherAuthorized()
    {
        string firstSessionId;
        using (HttpResponseMessage firstLogin = await LoginAsync(client, "student", "test123"))
        {
            Assert.AreEqual(HttpStatusCode.OK, firstLogin.StatusCode);
            firstSessionId = GetSessionId(firstLogin);
        }

        string secondSessionId;
        using (HttpResponseMessage secondLogin = await LoginAsync(client, "student", "test123"))
        {
            Assert.AreEqual(HttpStatusCode.OK, secondLogin.StatusCode);
            secondSessionId = GetSessionId(secondLogin);
        }

        Assert.AreNotEqual(firstSessionId, secondSessionId);

        using (var logoutRequest = new HttpRequestMessage(HttpMethod.Post, "auth/logout"))
        {
            logoutRequest.Headers.Add("Cookie", $"sessionId={firstSessionId}");
            using HttpResponseMessage logoutResponse = await client.SendAsync(logoutRequest);
            Assert.AreEqual(HttpStatusCode.OK, logoutResponse.StatusCode);
        }

        using (HttpResponseMessage firstProfile = await GetProfileWithSessionAsync(firstSessionId))
        {
            Assert.AreEqual(HttpStatusCode.Unauthorized, firstProfile.StatusCode);
        }

        using (HttpResponseMessage secondProfile = await GetProfileWithSessionAsync(secondSessionId))
        {
            Assert.AreEqual(HttpStatusCode.OK, secondProfile.StatusCode);
        }
    }

    private Uri CreateBaseAddress()
    {
        return new Uri($"http://127.0.0.1:{port}/");
    }

    private async Task<HttpResponseMessage> GetProfileWithSessionAsync(string sessionId)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "user/profile");
        request.Headers.Add("Cookie", $"sessionId={sessionId}");
        return await client.SendAsync(request);
    }

    private static async Task<HttpResponseMessage> LoginAsync(HttpClient httpClient, string login, string password)
    {
        using var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["login"] = login,
            ["password"] = password
        });

        return await httpClient.PostAsync("auth/login", form);
    }

    private static string GetSessionId(HttpResponseMessage response)
    {
        string setCookie = GetSingleSetCookie(response);
        Match match = Regex.Match(setCookie, @"^sessionId=([0-9a-f]{32})(;|$)");

        Assert.IsTrue(match.Success, $"Неожиданный Set-Cookie: {setCookie}");
        return match.Groups[1].Value;
    }

    private static string GetSingleSetCookie(HttpResponseMessage response)
    {
        Assert.IsTrue(response.Headers.TryGetValues("Set-Cookie", out IEnumerable<string>? values));
        return values!.Single();
    }

    private static int GetFreePort()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        return ((IPEndPoint)listener.LocalEndpoint).Port;
    }
}
