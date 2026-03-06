using System.Text;

namespace codecrafters_http_server.src;

public class Response
{
    public const string HTTP_VERSION = "HTTP/1.1";
    public int StatusCode { get; set; }
    public List<string> Headers { get; set; }
    public string Body { get; set; }

    public Response(int statusCode, List<string> headers, string body)
    {
        StatusCode = statusCode;
        Headers = headers;
        Body = body;
    }

    public override string ToString()
    {
        return $"{HTTP_VERSION} {StatusCode} {GetReasonPhrase()}\r\n{string.Join("\r\n", Headers)}\r\n\r\n{Body}";
    }

    public byte[] ToBytes()
    {
        return Encoding.UTF8.GetBytes(ToString());
    }

    private string GetReasonPhrase()
    {
        return StatusCode switch
        {
            200 => "OK",
            404 => "Not Found",
            _ => ""
        };
    }
}