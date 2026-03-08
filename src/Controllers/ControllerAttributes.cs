namespace codecrafters_http_server.src.Controllers;

[AttributeUsage(AttributeTargets.Class)]
public class ControllerAttribute : Attribute
{
    public string Path { get; }

    public ControllerAttribute(string path)
    {
        Path = path;
    }
}

[AttributeUsage(AttributeTargets.Method)]
public class HttpGetAttribute : Attribute
{
    public string? Path { get; }

    public HttpGetAttribute(string? path = null)
    {
        Path = path;
    }
}

[AttributeUsage(AttributeTargets.Method)]
public class HttpPostAttribute : Attribute
{
    public string? Path { get; }

    public HttpPostAttribute(string? path = null)
    {
        Path = path;
    }
}
