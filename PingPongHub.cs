namespace PingPong
{
    public class PingPongHub:Hub
    {
        public void Ping()
        {
            Clients.All.SendAsync("pong");
        }
    }
}
