using MiniHttpServer.Framework;
using MiniHttpServer.Services.Authentication;

namespace MiniHttpServer;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Чтобы начать работу сервера введите: start");
        string? command = Console.ReadLine()?.Trim().ToLower();

        if (!File.Exists("settings.json"))
        {
            Console.WriteLine("Отсутствует settings.json");
            return;
        }

        if (command != "start")
        {
            return;
        }

        var server = new HttpServer(new UserSessionService());
        server.ServerStart();
        Console.WriteLine("Чтобы закончить работу сервера введите: stop");

        while (true)
        {
            string? input = Console.ReadLine()?.Trim().ToLower();
            if (input == "stop" || input == "exit")
            {
                server.ServerStop();
                return;
            }
            Console.WriteLine("Неизвестная команда");
        }
    }
}
