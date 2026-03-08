using System.Net;
using System.Net.Sockets;
using codecrafters_http_server.src;

TcpListener server = new TcpListener(IPAddress.Any, 4221);
server.Start();

HttpRequestPipeline.AddMiddleware(new LoggerMiddleware());

// TODO: move the below code outside Server.cs
while (true)
{
    var socket = server.AcceptSocket(); // wait for client
    var app = new HttpRequestPipeline()
    {
        OnErrorAction = async (socket) =>
        {
            var response = new HttpResponse(500);
            await socket.SendAsync(response.ToBytes());
        }
    };
    _ = Task.Run(() => app.RunAsync(socket, args));
}
