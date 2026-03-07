using System.Net.Sockets;
using System.Text;

namespace codecrafters_http_server.src;

public class MiddlewarePipeline
{
    public const int BUFFER_SIZE = 1_024;
    public static List<Func<HttpRequest, Task>> Pipeline { get; set; } = [];
    public required Func<Socket, Task> OnErrorAction { get; set; } 

    public static void AddMiddleware(Func<HttpRequest, Task> func)
    {
        Pipeline.Add(func);
    }

    public async Task Run(Socket socket, string[] args)
    {
        try
        {
            var buffer = new byte[BUFFER_SIZE];
            var received = await socket.ReceiveAsync(buffer);
            var rawRequest = Encoding.UTF8.GetString(buffer, 0, received);
            var request = new HttpRequest(rawRequest);

            foreach (var p in Pipeline)
            {
                await p.Invoke(request);
            }
            
            await ClientHandler.HandleRequestAsync(socket, args, request);
        }
        catch
        {
            await OnErrorAction.Invoke(socket);
        }

    }
}