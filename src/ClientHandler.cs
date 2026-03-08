using System.Text;
using System.IO.Compression;

namespace codecrafters_http_server.src;

public static class ClientHandler
{
    public static async Task HandleRequestAsync(HttpContext ctx)
    {
        HttpResponse response;

        if (ctx.Request.Target.StartsWith("/echo"))
        {
            var content = ctx.Request.Target["/echo/".Length..];
            var length = content.Length;
            var statusCode = 200;
            var headers = new Dictionary<string, string>
            {
                { "Content-Type", "text/plain" },
                { "Content-Length", length.ToString() }
            };

            response = new HttpResponse(statusCode, headers, content);
        }
        else if (ctx.Request.Target.StartsWith("/user-agent"))
        {
            var content = ctx.Request.Headers["User-Agent"];
            var length = content.Length;
            var statusCode = 200;
            var headers = new Dictionary<string, string>
            {
                { "Content-Type", "text/plain" },
                { "Content-Length", length.ToString() }
            };

            response = new HttpResponse(statusCode, headers, content);
        }
        else if (ctx.Request.Target.StartsWith("/files") && ctx.Request.Method == HttpMethods.GET)
        {
            var dir = ctx.Args[1];
            var fileName = ctx.Request.Target["/files/".Length..];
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
                response = new HttpResponse(404);
            }
        }
        else if (ctx.Request.Target.StartsWith("/files") && ctx.Request.Method == HttpMethods.POST)
        {
            var dir = ctx.Args[1];
            var fileName = ctx.Request.Target["/files/".Length..];
            var filePath = dir + fileName;
            var content = ctx.Request.Body;

            using var file = File.Create(filePath);
            await file.WriteAsync(Encoding.UTF8.GetBytes(content));

            response = new HttpResponse(201);
        }
        else
        {
            var statusCode = string.Equals(ctx.Request.Target, "/") ? 200 : 404;
            response = new HttpResponse(statusCode);
        }

        ctx.Response = response;
        ApplyCompressingIfPossible(ctx);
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

            ctx.Response.Body = compressedBytes.ToString()!;
            ctx.Response.Headers["Content-Length"] = compressedBytes.Length.ToString();
        }

        ctx.Response.Headers.Add("Content-Encoding", chosen);
    }
}