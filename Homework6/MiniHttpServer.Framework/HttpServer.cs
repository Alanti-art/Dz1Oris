using System.Net;
using System.Text.Json;
using MiniHttpServer.Framework.Authentication;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Handlers;

namespace MiniHttpServer.Framework;

public class HttpServer
{
    private readonly HttpListener server;
    private readonly string urlPrefix;
    private readonly IUserSessionService sessionService;

    public HttpServer(IUserSessionService sessionService)
    {
        this.sessionService = sessionService;

        string settingsJson = File.ReadAllText("settings.json");
        ServerSettings setting = JsonSerializer.Deserialize<ServerSettings>(settingsJson)
            ?? throw new InvalidOperationException("Не удалось прочитать настройки сервера.");

        server = new HttpListener();
        string path = setting.Path?.Trim('/') ?? "";
        urlPrefix = string.IsNullOrEmpty(path)
            ? $"http://{setting.Host}:{setting.Port}/"
            : $"http://{setting.Host}:{setting.Port}/{path}/";
        server.Prefixes.Add(urlPrefix);
    }

    public void ServerStart()
    {
        server.Start();
        _ = StartAsync();
        Console.WriteLine("Сервер работает и слушает " + urlPrefix);
    }

    public void ServerStop()
    {
        server.Stop();
    }

    private async Task StartAsync()
    {
        while (server.IsListening)
        {
            HttpListenerContext context;
            try
            {
                context = await server.GetContextAsync();
            }
            catch (Exception ex) when (ex is HttpListenerException or ObjectDisposedException)
            {
                Console.WriteLine("Сервер завершил работу");
                return;
            }

            try
            {
                await ProcessRequestAsync(context);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                try
                {
                    context.Response.StatusCode = 500;
                    context.Response.Close();
                }
                catch
                {
                }
            }
        }
    }

    private async Task ProcessRequestAsync(HttpListenerContext context)
    {
        RequestHandler staticFileHandler = new StaticFilesHandler();
        RequestHandler controllerHandler = new ControllersHandler(sessionService);
        staticFileHandler.Successor = controllerHandler;

        Console.WriteLine($"Обработан запрос: {context.Request.Url}");
        await staticFileHandler.HandleRequest(context);
    }
}
