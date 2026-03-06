using System.Net.Sockets;
using System.Text;
using codecrafters_http_server.src;

namespace codecrafters_http_server;

public static class ClientHandler
{
    public const int BUFFER_SIZE = 1_024;

    public static async Task HandleRequestAsync(Socket socket, string[] args)
    {
        var buffer = new byte[BUFFER_SIZE];
        var received = await socket.ReceiveAsync(buffer);
        var rawRequest = Encoding.UTF8.GetString(buffer, 0, received);
        var request = new HttpRequest(rawRequest);
        HttpResponse response;

        if (request.Target.StartsWith("/echo"))
        {
            var content = request.Target["/echo/".Length..];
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
        else if (request.Target.StartsWith("/files") && request.Method == HttpMethods.GET)
        {
            var dir = args[1];
            var fileName = request.Target["/files/".Length..];
            var filePath = dir + fileName;

            if (File.Exists(filePath))
            {
                byte[] fileBytes = File.ReadAllBytes(filePath);

                var content = Encoding.UTF8.GetString(fileBytes);
                var length = fileBytes.Length;
                var statusCode = 200;
                var headers = new Dictionary<string, string>
                {
                    { "Content-Type", "application/octet-stream" },
                    { "Content-Length", length.ToString() }
                };

                response = new HttpResponse(statusCode, headers, content);
            }
            else
            {
                response = new HttpResponse(404, [], "");
            }
        }
        else if (request.Target.StartsWith("/files") && request.Method == HttpMethods.POST)
        {
            var dir = args[1];
            var fileName = request.Target["/files/".Length..];
            var filePath = dir + fileName;
            var content = request.Body;

            using var file = File.Create(filePath);
            await file.WriteAsync(Encoding.UTF8.GetBytes(content));

            response = new HttpResponse(201, [], "");
        }
        else
        {
            var statusCode = string.Equals(request.Target, "/") ? 200 : 404;
            response = new HttpResponse(statusCode, [], "");
        }


        await socket.SendAsync(response.ToBytes());
    }
}