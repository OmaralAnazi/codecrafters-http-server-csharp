namespace codecrafters_http_server.src.Controllers;

public interface IController { }

public abstract class ControllerBase : IController
{
    public HttpContext Context { get; set; } = null!;
}
