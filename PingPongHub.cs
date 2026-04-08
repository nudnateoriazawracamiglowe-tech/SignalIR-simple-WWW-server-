using Microsoft.AspNetCore.SignalR; 
namespace PingPong
{
    public class PingPongHub:Hub
    {
        public async Task Ping()
        {
           await Clients.All.SendAsync("pong");
        }
    }
}
