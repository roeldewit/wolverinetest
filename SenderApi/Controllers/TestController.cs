using MessageContracts;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Wolverine;

namespace SenderApi.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class TestController : ControllerBase
    {
        private readonly IMessageBus messageBus;

        public TestController(IMessageBus messageBus)
        {
            this.messageBus = messageBus;
        }

        [HttpGet]
        public async Task<IActionResult> SendMessage()
        {
            await messageBus.PublishAsync(new TestMessage { Name = "Brian" });

            return Ok();
        }
    }
}
