namespace codecrafters_http_server.src;

public class HttpContext
{
    public required HttpRequest Request { get; set; }
    public HttpResponse? Response { get; set; }
    public required string[] Args { get; set; } 
}