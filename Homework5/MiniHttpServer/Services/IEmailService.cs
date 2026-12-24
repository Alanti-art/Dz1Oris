namespace MiniHttpServer.Services
{
    public interface IEmailService
    {
        void SendTestEmail(string to);
        void SendSteamCards(string to, string hero, IEnumerable<string> cards);
    }
}
