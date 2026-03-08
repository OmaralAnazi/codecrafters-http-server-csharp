namespace codecrafters_http_server.src.Controllers;

[Controller("/echo")]
public class EchoController : ControllerBase
{
    [HttpGet("{text}")]
    public Task<HttpResponse> Echo(string text)
    {
        var headers = new Dictionary<string, string>
        {
            { "Content-Type", "text/plain" },
            { "Content-Length", text.Length.ToString() }
        };
        return Task.FromResult(new HttpResponse(200, headers, text));
    }
}
