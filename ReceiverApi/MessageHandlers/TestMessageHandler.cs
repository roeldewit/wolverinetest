using MessageContracts;
using System;
using System.Threading.Tasks;
using Wolverine.Attributes;

namespace ReceiverApi.MessageHandlers
{
    [WolverineHandler]
    public class TestMessageHandler
    {
        public async Task HandleAsync(TestMessage message)
        {
            Console.WriteLine(message.Name);
        }
    }
}
