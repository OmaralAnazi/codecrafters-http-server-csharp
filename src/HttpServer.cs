using System.Net;
using System.Net.Sockets;

namespace codecrafters_http_server.src;

public class HttpServer(int port = 4221)
{
    private readonly int Port = port;

    public HttpServer AddMiddleware(IMiddleware middleware)
    {
        HttpRequestPipeline.AddMiddleware(middleware);
        return this;
    }

    public void Run(string[] args)
    {
        var listener = new TcpListener(IPAddress.Any, Port);
        listener.Start();

        while (true)
        {
            var socket = listener.AcceptSocket();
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
