using System.IO.Compression;
using System.Reflection;
using System.Text;

namespace codecrafters_http_server.src.Routing;

public static class ControllerHandler
{
    public static async Task HandleRequestAsync(HttpContext ctx)
    {
        HttpResponse response;

        var routeTable = RouteTable.Current;
        var match = routeTable?.FindRoute(ctx.Request.Method, ctx.Request.Target);

        if (match == null)
        {
            response = new HttpResponse(404);
        }
        else
        {
            var controller = (ControllerBase)Activator.CreateInstance(match.Route.ControllerType)!;
            controller.Context = ctx;

            var action = match.Route.Action;
            var args = BindParameters(action, match.RouteParams);

            var result = action.Invoke(controller, args);

            if (result is Task<HttpResponse> task)
                response = await task;
            else if (result is HttpResponse res)
                response = res;
            else
                response = new HttpResponse(500);
        }

        ctx.Response = response;
        ApplyCompressingIfPossible(ctx);
    }

    private static object?[] BindParameters(MethodInfo action, Dictionary<string, string> routeParams)
    {
        var parameters = action.GetParameters();
        var args = new object?[parameters.Length];

        for (var i = 0; i < parameters.Length; i++)
        {
            var param = parameters[i];
            if (routeParams.TryGetValue(param.Name ?? "", out var value))
                args[i] = Convert.ChangeType(value, param.ParameterType);
        }

        return args;
    }

    private static void ApplyCompressingIfPossible(HttpContext ctx)
    {
        if (ctx.Response == null) return;

        ctx.Request.Headers.TryGetValue("Accept-Encoding", out var acceptEncoding);
        if (acceptEncoding == null) return;

        var accepted = acceptEncoding
            .Split(',')
            .Select(s => s.Split(';')[0].Trim())
            .Where(s => !string.IsNullOrEmpty(s));

        var supported = new[] { "gzip" };
        var chosen = supported.FirstOrDefault(s =>
            accepted.Contains(s, StringComparer.OrdinalIgnoreCase));

        if (chosen == null) return;

        if (chosen == "gzip")
        {
            var bodyBytes = Encoding.UTF8.GetBytes(ctx.Response.Body);
            using var outputStream = new MemoryStream();
            using (var gzipStream = new GZipStream(outputStream, CompressionMode.Compress)) {
                gzipStream.Write(bodyBytes, 0, bodyBytes.Length);
            }
            var compressedBytes = outputStream.ToArray();

            ctx.Response.BodyBytes = compressedBytes;
            ctx.Response.Headers["Content-Length"] = compressedBytes.Length.ToString();
        }

        ctx.Response.Headers.Add("Content-Encoding", chosen);
    }
}
