using System.Text.Json;

namespace MiniHttpServer
{
    public sealed class ConfigurationManager
    {
        private static readonly Lazy<ConfigurationManager> instance =
            new Lazy<ConfigurationManager>(() => new ConfigurationManager());

        public static ConfigurationManager Instance => instance.Value;

        public ServerSettings Settings { get; }

        private ConfigurationManager()
        {
            string json = File.ReadAllText("settings.json");
            Settings = JsonSerializer.Deserialize<ServerSettings>(json)
                ?? throw new InvalidOperationException("Не удалось прочитать настройки сервера.");
        }
    }
}