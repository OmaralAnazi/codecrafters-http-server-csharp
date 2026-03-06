using System.Net;
using System.Net.Sockets;
using System.Text;
using codecrafters_http_server.src;

// You can use print statements as follows for debugging, they'll be visible when running tests.
Console.WriteLine("Logs from your program will appear here!");

// TODO: Uncomment the code below to pass the first stage
TcpListener server = new TcpListener(IPAddress.Any, 4221);
server.Start();

while (true)
{
    var socket = server.AcceptSocket(); // wait for client

    var buffer = new byte[1_024];
    var received = await socket.ReceiveAsync(buffer);
    var rawRequest = Encoding.UTF8.GetString(buffer, 0, received);
    var request = new Request(rawRequest);

    var statusCode = 200;

    if (!string.Equals(request.Target, "/", StringComparison.OrdinalIgnoreCase))
    {
        statusCode = 404;
    }

    var response = new Response(statusCode, [], "");

    if (request.Target.StartsWith("/echo"))
    {
        var content = request.Target.Replace("/echo/", "");
        var length = content.Length;
        statusCode = 200;
        var headers = new Dictionary<string, string>
        {
            { "Content-Type", "text/plain" },
            { "Content-Length", length.ToString() }
        };

        response = new Response(statusCode, headers, content);
    }

    if (request.Target.StartsWith("/user-agent"))
    {
        var content = request.Headers["User-Agent"];
        var length = content.Length;
        statusCode = 200;
        var headers = new Dictionary<string, string>
        {
            { "Content-Type", "text/plain" },
            { "Content-Length", length.ToString() }
        };

        response = new Response(statusCode, headers, content);
    }

    await socket.SendAsync(response.ToBytes());
}
