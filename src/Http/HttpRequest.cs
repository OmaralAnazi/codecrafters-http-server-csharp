namespace codecrafters_http_server.src.Http;

public class HttpRequest
{
    public const string HTTP_VERSION = "HTTP/1.1";
    public HttpMethod Method { get; set; }
    public string Target { get; set; }
    public Dictionary<string, string> Headers { get; set; } = new();
    public string Body { get; set; } = string.Empty;

    public HttpRequest(string rawRequest)
    {
        var splitedRawRequest = rawRequest.Split("\r\n");
        var requestLine = splitedRawRequest[0];

        var splitedLineRequest = requestLine.Split(" ");
        var methodString = splitedLineRequest[0];
        Target = splitedLineRequest[1]; 

        if (string.Equals(methodString, "GET"))
        {
            Method = HttpMethod.GET;
        }

        if (string.Equals(methodString, "POST"))
        {
            Method = HttpMethod.POST;
        }

        bool readingHeaders = true;
        for (int i = 1; i < splitedRawRequest.Length; i++)
        {
            var content = splitedRawRequest[i];
            if (content == string.Empty)
            {
                readingHeaders = false;
            }

            if (readingHeaders)
            {
                var key = content.Split(":")[0].Trim();
                var value = content.Split(":")[1].Trim();
                Headers.Add(key, value);
            }
            else
            {
                Body += content;
            }
        }
    }
}
