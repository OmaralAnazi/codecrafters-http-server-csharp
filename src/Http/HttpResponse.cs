using System.Text;

namespace codecrafters_http_server.src.Http;

public class HttpResponse
{
    public const string HTTP_VERSION = "HTTP/1.1";
    public int StatusCode { get; set; }
    public Dictionary<string, string> Headers { get; set; }
    public string Body { get; set; }
    public byte[]? BodyBytes { get; set; } // For binary body (e.g. gzip-compressed)

    public HttpResponse(int statusCode, Dictionary<string, string>? headers = null, string? body = null)
    {
        StatusCode = statusCode;
        Headers = headers ?? new Dictionary<string, string> { ["Content-Length"] = "0" };
        Body = body ?? "";
    }

    public override string ToString()
    {
        var headersText = string.Join("\r\n", Headers.Select(h => $"{h.Key}: {h.Value}"));
        var body = BodyBytes != null ? "(binary)" : Body;
        return $"{HTTP_VERSION} {StatusCode} {GetReasonPhrase()}\r\n{headersText}\r\n\r\n{body}";
    }

    public byte[] ToBytes()
    {
        var statusLine = $"{HTTP_VERSION} {StatusCode} {GetReasonPhrase()}\r\n";
        var headersText = string.Join("\r\n", Headers.Select(h => $"{h.Key}: {h.Value}"));
        var headerBlock = statusLine + headersText + "\r\n\r\n";
        var headerBytes = Encoding.UTF8.GetBytes(headerBlock);

        if (BodyBytes != null && BodyBytes.Length > 0)
            return headerBytes.Concat(BodyBytes).ToArray();
        return headerBytes.Concat(Encoding.UTF8.GetBytes(Body)).ToArray();
    }

    private string GetReasonPhrase()
    {
        return StatusCode switch
        {
            200 => "OK",
            201 => "Created",
            404 => "Not Found",
            _ => ""
            // Add more status codes as needed
        };
    }
}
