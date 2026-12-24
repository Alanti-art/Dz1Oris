using System.Net;
using System.Reflection;
using System.Text;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Authentication;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Handlers;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Framework.Handlers;

public class ControllersHandler : RequestHandler
{
    private readonly IUserSessionService _sessionService;

    public ControllersHandler(IUserSessionService sessionService)
    {
        _sessionService = sessionService;
    }

    public override async Task HandleRequest(HttpListenerContext context)
    {
        var request = context.Request;
        string requestPath = request.Url!.LocalPath;
        var response = context.Response;
        bool isHandleByController = !Path.HasExtension(requestPath);

        Console.WriteLine($"Внимание запрос: {requestPath}");

        if (!isHandleByController)
        {
            if (Successor != null)
            {
                await Successor.HandleRequest(context);
                return;
            }

            response.StatusCode = 404;
            response.Close();
            return;
        }

        string[] urlParts = request.Url.Segments
            .Skip(1)
            .Select(part => part.Replace("/", ""))
            .Where(part => !string.IsNullOrEmpty(part))
            .ToArray();

        if (urlParts.Length < 1)
        {
            response.StatusCode = 400;
            response.Close();
            return;
        }

        string controllerRoute = urlParts[0];
        string methodRoute = urlParts.Length >= 2 ? urlParts[1] : "";

        Type? controllerClass = null;
        foreach (Assembly assembly in GetCandidateAssemblies())
        {
            foreach (Type type in GetLoadableTypes(assembly))
            {
                var controllerAttr = type.GetCustomAttribute<HttpController>();
                if (controllerAttr != null && controllerAttr.Route.Equals(controllerRoute, StringComparison.OrdinalIgnoreCase))
                {
                    controllerClass = type;
                    break;
                }
            }
            if (controllerClass != null)
            {
                break;
            }
        }

        if (controllerClass == null)
        {
            response.StatusCode = 404;
            response.Close();
            return;
        }

        MethodInfo? methodToCall = null;
        foreach (MethodInfo method in controllerClass.GetMethods())
        {
            if (request.HttpMethod == "GET")
            {
                var methodAttr = method.GetCustomAttribute<GETAttribute>();
                if (methodAttr != null && methodAttr.Route == methodRoute)
                {
                    methodToCall = method;
                    break;
                }
            }
            else if (request.HttpMethod == "POST")
            {
                var methodAttr = method.GetCustomAttribute<POSTAttribute>();
                if (methodAttr != null && methodAttr.Route == methodRoute)
                {
                    methodToCall = method;
                    break;
                }
            }
        }

        if (methodToCall == null)
        {
            response.StatusCode = 404;
            response.Close();
            return;
        }

        Dictionary<string, string> form = new Dictionary<string, string>();
        if (request.HttpMethod == "POST")
        {
            using StreamReader reader = new StreamReader(request.InputStream, Encoding.UTF8);
            string body = await reader.ReadToEndAsync();
            string[] pairs = body.Split('&');
            foreach (string pair in pairs)
            {
                string[] parts = pair.Split('=');
                if (parts.Length == 2)
                {
                    string name = Uri.UnescapeDataString(parts[0].Replace("+", " "));
                    string value = Uri.UnescapeDataString(parts[1].Replace("+", " "));
                    form[name] = value;
                }
            }
        }

        ParameterInfo[] methodParams = methodToCall.GetParameters();
        object?[] args = new object?[methodParams.Length];
        int urlPartIndex = 2;

        for (int i = 0; i < methodParams.Length; i++)
        {
            ParameterInfo param = methodParams[i];
            string paramName = param.Name ?? "";
            if (param.GetCustomAttribute<FormDataAttribute>() != null)
            {
                args[i] = form.TryGetValue(paramName, out string? value) ? value : null;
            }
            else if (request.QueryString[paramName] != null)
            {
                args[i] = Convert.ChangeType(request.QueryString[paramName], param.ParameterType);
            }
            else if (urlPartIndex < urlParts.Length)
            {
                args[i] = Convert.ChangeType(urlParts[urlPartIndex], param.ParameterType);
                urlPartIndex++;
            }
            else
            {
                args[i] = param.ParameterType.IsValueType
                    ? Activator.CreateInstance(param.ParameterType)
                    : null;
            }
        }

        var controller = (BaseController)Activator.CreateInstance(controllerClass)!;
        controller.Initialize(context, _sessionService);

        if (!IsAuthorized(context, controllerClass, methodToCall))
        {
            response.StatusCode = 401;
            response.Close();
            return;
        }

        var result = methodToCall.Invoke(controller, args);
        if (result is IHttpResult typedResult)
        {
            byte[] buffer = typedResult.Execute(context);
            if (buffer.Length > 0)
            {
                response.ContentLength64 = buffer.Length;
                await response.OutputStream.WriteAsync(buffer);
            }
        }

        response.Close();
    }

    private bool IsAuthorized(HttpListenerContext context, Type controllerType, MethodInfo method)
    {
        bool requiresAuthorization =
            controllerType.IsDefined(typeof(AuthorizeAttribute), true)
            || method.IsDefined(typeof(AuthorizeAttribute), true);

        if (!requiresAuthorization)
        {
            return true;
        }

        string? sessionId = context.Request.Cookies["sessionId"]?.Value;
        return _sessionService.GetUserId(sessionId).HasValue;
    }

    private static IEnumerable<Assembly> GetCandidateAssemblies()
    {
        var assemblies = AppDomain.CurrentDomain.GetAssemblies().ToList();
        if (!assemblies.Any(a => a.GetName().Name == "MiniHttpServer"))
        {
            try
            {
                assemblies.Add(Assembly.Load("MiniHttpServer"));
            }
            catch
            {
            }
        }
        return assemblies;
    }

    private static IEnumerable<Type> GetLoadableTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException ex)
        {
            return ex.Types.Where(t => t != null)!;
        }
    }
}
