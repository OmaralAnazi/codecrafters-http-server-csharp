namespace codecrafters_http_server.src.Controllers;

[Controller("/user-agent")]
public class UserAgentController : ControllerBase
{
    [HttpGet]
    public Task<HttpResponse> Get()
    {
        var content = Context.Request.Headers["User-Agent"];
        var headers = new Dictionary<string, string>
        {
            { "Content-Type", "text/plain" },
            { "Content-Length", content.Length.ToString() }
        };
        return Task.FromResult(new HttpResponse(200, headers, content));
    }
}
