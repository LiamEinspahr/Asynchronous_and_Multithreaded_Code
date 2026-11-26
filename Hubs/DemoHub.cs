using Microsoft.AspNetCore.SignalR;

namespace Asynchronous_and_Multithreaded_Code.Hubs
{
    public class DemoHub : Hub
    {

        public async Task Ping(string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", message);
        }
    }
}
