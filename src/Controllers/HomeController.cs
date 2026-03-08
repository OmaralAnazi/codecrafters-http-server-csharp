namespace codecrafters_http_server.src.Controllers;

[Controller("/")]
public class HomeController : ControllerBase
{
    [HttpGet]
    public Task<HttpResponse> Index()
    {
        return Task.FromResult(new HttpResponse(200));
    }
}
