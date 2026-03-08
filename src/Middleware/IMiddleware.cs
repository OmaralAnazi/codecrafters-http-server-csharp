namespace codecrafters_http_server.src.Middleware;

public interface IMiddleware
{
    public Task InvokeAsync(HttpContext ctx, Func<Task> next);
}
