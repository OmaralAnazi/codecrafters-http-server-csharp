namespace codecrafters_http_server.src;

public class Request
{
    public const string HTTP_VERSION = "HTTP/1.1";
    public HttpMethods Method { get; set; }
    public string Target { get; set; }
    public List<string> Headers { get; set; }
    public string Body { get; set; }

    public Request(string rawRequest)
    {
        var splitedRawRequest = rawRequest.Split("\r\n");
        var requestLine = splitedRawRequest[0];

        var splitedLineRequest = requestLine.Split(" ");
        var methodString = splitedLineRequest[0];
        Target = splitedLineRequest[1]; 

        if (string.Equals(methodString, "GET"))
        {
            Method = HttpMethods.GET;
        }

        if (string.Equals(methodString, "POST"))
        {
            Method = HttpMethods.POST;
        }
    }

}