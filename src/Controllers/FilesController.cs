using System.Text;

namespace codecrafters_http_server.src.Controllers;

[Controller("/files")]
public class FilesController : ControllerBase
{
    [HttpGet("{filename}")]
    public async Task<HttpResponse> Get(string filename)
    {
        var dir = Context.Args[1];
        var filePath = dir + filename;

        if (!File.Exists(filePath))
            return new HttpResponse(404);

        var fileBytes = await File.ReadAllBytesAsync(filePath);
        var content = Encoding.UTF8.GetString(fileBytes);
        var headers = new Dictionary<string, string>
        {
            { "Content-Type", "application/octet-stream" },
            { "Content-Length", fileBytes.Length.ToString() }
        };
        return new HttpResponse(200, headers, content);
    }

    [HttpPost("{filename}")]
    public async Task<HttpResponse> Post(string filename)
    {
        var dir = Context.Args[1];
        var filePath = dir + filename;
        var content = Context.Request.Body;

        using var file = File.Create(filePath);
        await file.WriteAsync(Encoding.UTF8.GetBytes(content));
        
        return new HttpResponse(201);
    }
}
