using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MyHttpServer.Services.Authentication;

namespace MyHttpServer.Tests;

[TestClass]
public class UserSessionServiceTests
{
    private readonly UserSessionService service = new();

    [TestMethod]
    public void CreateSession_ReturnsNonEmptyUniqueIds()
    {
        string first = service.CreateSession(1);
        string second = service.CreateSession(1);

        Assert.IsFalse(string.IsNullOrWhiteSpace(first));
        Assert.IsFalse(string.IsNullOrWhiteSpace(second));
        Assert.AreNotEqual(first, second);
        Assert.AreEqual(32, first.Length);
        Assert.AreEqual(32, second.Length);
    }

    [TestMethod]
    public void GetUserId_ValidSession_ReturnsUserId()
    {
        string sessionId = service.CreateSession(42);

        int? userId = service.GetUserId(sessionId);

        Assert.AreEqual(42, userId);
    }

    [TestMethod]
    public void GetUserId_CalledTwice_ReturnsSameUserId()
    {
        string sessionId = service.CreateSession(7);

        Assert.AreEqual(7, service.GetUserId(sessionId));
        Assert.AreEqual(7, service.GetUserId(sessionId));
    }

    [DataTestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    [DataRow("unknown-session")]
    public void GetUserId_InvalidOrUnknownSession_ReturnsNull(string? sessionId)
    {
        Assert.IsNull(service.GetUserId(sessionId));
    }

    [TestMethod]
    public void GetUserId_RemovedSession_ReturnsNull()
    {
        string sessionId = service.CreateSession(1);

        service.RemoveSession(sessionId);

        Assert.IsNull(service.GetUserId(sessionId));
    }

    [DataTestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    [DataRow("unknown-session")]
    public void RemoveSession_InvalidOrUnknownSession_DoesNotThrow(string? sessionId)
    {
        service.RemoveSession(sessionId);

        Assert.IsNull(service.GetUserId(sessionId));
    }

    [TestMethod]
    public void Sessions_AreIndependent()
    {
        string first = service.CreateSession(1);
        string second = service.CreateSession(2);

        service.RemoveSession(first);

        Assert.IsNull(service.GetUserId(first));
        Assert.AreEqual(2, service.GetUserId(second));
    }

    [TestMethod]
    public void CreateSession_DifferentUsers_ReturnTheirOwnUserIds()
    {
        string first = service.CreateSession(10);
        string second = service.CreateSession(20);

        Assert.AreEqual(10, service.GetUserId(first));
        Assert.AreEqual(20, service.GetUserId(second));
    }
}
