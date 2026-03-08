namespace codecrafters_http_server.src;

public interface IMiddleware
{
    public Task InvokeAsync(HttpContext ctx, Func<Task> next);
}

public class LoggerMiddleware : IMiddleware
{
    public async Task InvokeAsync(HttpContext ctx, Func<Task> next)
    {
        Console.WriteLine("==========================================");
        Console.WriteLine($"Request Method: {ctx.Request.Method}");
        Console.WriteLine($"Request Target: {ctx.Request.Target}");
        Console.WriteLine($"Request Headers: {ctx.Request.Headers}");
        Console.WriteLine($"Request Body: {ctx.Request.Body}");
        Console.WriteLine("==========================================");

        await next();

        Console.WriteLine("==========================================");
        Console.WriteLine($"Response StatusCode: {ctx.Response?.StatusCode}");
        Console.WriteLine($"Response Headers: {ctx.Response?.Headers}");
        Console.WriteLine($"Response Body: {ctx.Response?.Body}");
        Console.WriteLine("==========================================");
    }
}