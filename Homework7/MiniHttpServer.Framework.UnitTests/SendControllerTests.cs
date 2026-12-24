using MimeKit;
using MiniHttpServer.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniHttpServer.Framework.UnitTests
{

    [TestClass]
    public class SendControllerTest
    {
        [TestClass]
        public class SendControllerTests
        {
            [TestMethod]
            public void SendNullAddressThrowsBeforeSendingEmail()
            {
                var controller = new SendController();

                Assert.ThrowsException<ArgumentNullException>(() => controller.Send(null!));
            }
        }
    }

}
