using System.Text;

namespace codecrafters_http_server.src;

public class Response
{
    public const string HTTP_VERSION = "HTTP/1.1";
    public int StatusCode { get; set; }
    public Dictionary<string, string> Headers { get; set; }
    public string Body { get; set; }

    public Response(int statusCode, Dictionary<string, string> headers, string body)
    {
        StatusCode = statusCode;
        Headers = headers;
        Body = body;
    }

    public override string ToString()
    {
        var headersText = string.Join("\r\n", Headers.Select(h => $"{h.Key}: {h.Value}"));
        return $"{HTTP_VERSION} {StatusCode} {GetReasonPhrase()}\r\n{headersText}\r\n\r\n{Body}";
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