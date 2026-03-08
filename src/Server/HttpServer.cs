using System.Net;
using System.Net.Sockets;
using System.Reflection;

namespace codecrafters_http_server.src.Server;

public class HttpServer
{
    private readonly int Port;

    public HttpServer(int port = 4221)
    {
        Port = port;
        RouteTable.Current = RouteBuilder.Build(Assembly.GetExecutingAssembly());
    }

    public HttpServer AddMiddleware(IMiddleware middleware)
    {
        HttpRequestPipeline.AddMiddleware(middleware);
        return this;
    }

    public void Run(string[] args)
    {
        var listener = new TcpListener(IPAddress.Any, Port);
        listener.Start();

        while (true) // Accept loop: each connection handled concurrently (Task.Run)
        {
            var socket = listener.AcceptSocket(); // New connection received; one pipeline per connection
            var pipeline = new HttpRequestPipeline()
            {
                OnErrorAction = async (sock) =>
                {
                    var response = new HttpResponse(500);
                    await sock.SendAsync(response.ToBytes());
                }
            };
            _ = Task.Run(() => pipeline.RunAsync(socket, args));
        }
    }
}
