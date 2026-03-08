using System.Reflection;
using HttpMethod = codecrafters_http_server.src.Http.HttpMethod;

namespace codecrafters_http_server.src.Routing;

public class RouteEntry
{
    public HttpMethod Method { get; init; }
    public string PathTemplate { get; init; } = "";
    public Type ControllerType { get; init; } = null!;
    public MethodInfo Action { get; init; } = null!;
}

public class RouteMatch
{
    public RouteEntry Route { get; init; } = null!;
    public Dictionary<string, string> RouteParams { get; init; } = new();
}

public class RouteTable
{
    public static RouteTable? Current { get; set; }

    public IReadOnlyList<RouteEntry> Routes { get; }

    public RouteTable(IEnumerable<RouteEntry> routes)
    {
        Routes = routes.ToList();
    }

    public RouteMatch? FindRoute(HttpMethod method, string path)
    {
        var pathWithoutQuery = path.Split('?')[0].Trim();

        foreach (var route in Routes)
        {
            if (route.Method != method) continue;
            if (TryMatch(pathWithoutQuery, route.PathTemplate, out var routeParams))
                return new RouteMatch { Route = route, RouteParams = routeParams };
        }

        return null;
    }

    private static bool TryMatch(string path, string template, out Dictionary<string, string> routeParams)
    {
        routeParams = new Dictionary<string, string>();

        var pathSegments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
        var templateSegments = template.Split('/', StringSplitOptions.RemoveEmptyEntries);

        if (pathSegments.Length != templateSegments.Length) return false;

        for (var i = 0; i < templateSegments.Length; i++)
        {
            var templateSeg = templateSegments[i];
            var pathSeg = pathSegments[i];

            if (templateSeg.StartsWith('{') && templateSeg.EndsWith('}'))
            {
                var paramName = templateSeg[1..^1];
                routeParams[paramName] = pathSeg;
            }
            else if (!string.Equals(templateSeg, pathSeg, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        return true;
    }
}
