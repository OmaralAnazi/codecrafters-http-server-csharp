using System.Net.Sockets;
using System.Text;
using codecrafters_http_server.src;

namespace codecrafters_http_server;

public static class ClientHandler
{
    public const int BUFFER_SIZE = 1_024;

    public static async Task HandleRequestAsync(Socket socket)
    {
        var buffer = new byte[BUFFER_SIZE];
        var received = await socket.ReceiveAsync(buffer);
        var rawRequest = Encoding.UTF8.GetString(buffer, 0, received);
        var request = new HttpRequest(rawRequest);
        HttpResponse response;

        if (request.Target.StartsWith("/echo"))
        {
            var content = request.Target.Replace("/echo/", "");
            var length = content.Length;
            var statusCode = 200;
            var headers = new Dictionary<string, string>
            {
                { "Content-Type", "text/plain" },
                { "Content-Length", length.ToString() }
            };

            response = new HttpResponse(statusCode, headers, content);
        }
        else if (request.Target.StartsWith("/user-agent"))
        {
            var content = request.Headers["User-Agent"];
            var length = content.Length;
            var statusCode = 200;
            var headers = new Dictionary<string, string>
            {
                { "Content-Type", "text/plain" },
                { "Content-Length", length.ToString() }
            };

            response = new HttpResponse(statusCode, headers, content);
        }
        else
        {
            var statusCode = string.Equals(request.Target, "/") ? 200 : 404;
            response = new HttpResponse(statusCode, [], "");
        }


        await socket.SendAsync(response.ToBytes());
    }
}