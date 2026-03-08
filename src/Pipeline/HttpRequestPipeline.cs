using System.Net.Sockets;
using System.Text;

namespace codecrafters_http_server.src.Pipeline;

public class HttpRequestPipeline
{
    public const int BUFFER_SIZE = 1_024;
    public required Func<Socket, Task> OnErrorAction { get; set; } 
    private static List<IMiddleware> Middlewares { get; set; } = [];

    public static void AddMiddleware(IMiddleware middleware)
    {
        Middlewares.Add(middleware);
    }

    public async Task RunAsync(Socket socket, string[] args)
    {
        try
        {
            while(true) // Persistent connections: loop until Connection: close
            {
                var ctx = await CreateHttpContextAsync(socket, args);

                if (!RequestReceived(ctx)) continue; // No request yet; keep waiting

                var pipeline = BuildHttpRequestPipelineAsync(ctx);

                await pipeline();

                if (ctx.Response == null) throw new Exception("No response found");

                var closed = ShouldCloseConnection(ctx);

                await socket.SendAsync(ctx.Response.ToBytes());

                if (closed)
                {
                    socket.Close();
                    break;
                }
            }
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception);
            await OnErrorAction.Invoke(socket);
        }
    }

    private bool ShouldCloseConnection(HttpContext ctx)
    {
        ctx.Request.Headers.TryGetValue("Connection", out var connection);
        var shouldClose = string.Equals(connection, "close", StringComparison.OrdinalIgnoreCase);
        
        if (shouldClose)
        {
            ctx.Response!.Headers["Connection"] = "close";
        }
        
        return shouldClose;
    }

    private bool RequestReceived(HttpContext ctx)
    {
        var reqText = ctx.Request.ToString();
        return reqText != null && reqText.Length > 0;
    }

    private Func<Task> BuildHttpRequestPipelineAsync(HttpContext ctx)
    {
        // Build chain inside-out: start with endpoints handler as core, then wrap each middleware (last→first).
        // Each middleware gets 'next' = the rest of the chain.

        Func<Task> pipeline = async () => await ControllerHandler.HandleRequestAsync(ctx);

        for (int i = Middlewares.Count - 1; i >= 0; i--)
        {
            var m = Middlewares[i].InvokeAsync;
            var next = pipeline;
            pipeline = () => m(ctx, next);
        }

        return pipeline;
    }

    private async Task<HttpContext> CreateHttpContextAsync(Socket socket, string[] args)
    {
        var buffer = new byte[BUFFER_SIZE];
        var received = await socket.ReceiveAsync(buffer);
        var rawRequest = Encoding.UTF8.GetString(buffer, 0, received);
        var request = new HttpRequest(rawRequest);

        var ctx = new HttpContext()
        {
            Request = request,
            Response = null,
            Args = args // Used for file endpoints as required by CodeCrafters
        };

        return ctx;
    }
}
