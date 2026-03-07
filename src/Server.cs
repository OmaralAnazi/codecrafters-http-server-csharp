using System.Net;
using System.Net.Sockets;
using codecrafters_http_server.src;

MiddlewarePipeline.AddMiddleware(async (request) =>
{
    // TODO: this middleware for logging

    Console.WriteLine($"Request Method: {request.Method}");
    Console.WriteLine($"Request Target: {request.Target}");
    Console.WriteLine($"Request Headers: {request.Headers}");
    Console.WriteLine($"Request Body: {request.Body}");
});

TcpListener server = new TcpListener(IPAddress.Any, 4221);
server.Start();

while (true)
{
    var socket = server.AcceptSocket(); // wait for client
    var app = new MiddlewarePipeline()
    {
        OnErrorAction = async (socket) =>
        {
            var response = new HttpResponse(500);
            await socket.SendAsync(response.ToBytes());
        }
    };
    _ = Task.Run(() => app.Run(socket, args));
}
