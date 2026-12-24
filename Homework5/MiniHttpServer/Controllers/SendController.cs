using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Services;

namespace MiniHttpServer.Controllers
{
    [HttpController("home-work")]
    public class SendController : BaseController
    {
        private readonly IEmailService _emailService = new EmailService();

        [GET("send")]
        public void Send(string to)
        {
            _emailService.SendTestEmail(to);
        }
    }
}
