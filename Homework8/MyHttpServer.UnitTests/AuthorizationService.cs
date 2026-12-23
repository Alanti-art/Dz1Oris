using System;
using System.Reflection;
using MyHttpServer.frameworks.Аttributes;
using MyHttpServer.frameworks.Authentication;

namespace MyHttpServer.Tests;

public class AuthorizationService
{
    private readonly IUserSessionService _sessionService;

    public AuthorizationService(IUserSessionService sessionService)
    {
        _sessionService = sessionService;
    }

    public bool IsAuthorized(Type controllerType, MethodInfo method, string? sessionId)
    {
        bool requiresAuthorization =
            controllerType.IsDefined(
                typeof(AuthorizeAttribute), true)
            || method.IsDefined(
                typeof(AuthorizeAttribute), true);

        if (!requiresAuthorization)
            return true;

        int? userId = _sessionService.GetUserId(sessionId);

        return userId.HasValue;
    }
}
