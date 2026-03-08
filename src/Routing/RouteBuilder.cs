using System.Reflection;
using HttpMethod = codecrafters_http_server.src.Http.HttpMethod;

namespace codecrafters_http_server.src.Routing;

public static class RouteBuilder
{
    public static RouteTable Build(Assembly? assembly = null)
    {
        assembly ??= Assembly.GetExecutingAssembly();
        var routes = new List<RouteEntry>();

        var controllerTypes = assembly.GetTypes()
            .Where(t => typeof(IController).IsAssignableFrom(t) && t.IsClass && !t.IsAbstract);

        foreach (var controllerType in controllerTypes)
        {
            var controllerAttr = controllerType.GetCustomAttribute<ControllerAttribute>();
            if (controllerAttr == null) continue;

            var controllerPath = controllerAttr.Path.Trim('/');

            var methods = controllerType.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

            foreach (var method in methods)
            {
                var httpGet = method.GetCustomAttribute<HttpGetAttribute>();
                var httpPost = method.GetCustomAttribute<HttpPostAttribute>();

                if (httpGet != null)
                    AddRoute(routes, HttpMethod.GET, controllerPath, httpGet.Path, controllerType, method);
                if (httpPost != null)
                    AddRoute(routes, HttpMethod.POST, controllerPath, httpPost.Path, controllerType, method);
            }
        }

        return new RouteTable(routes);
    }

    private static void AddRoute(
        List<RouteEntry> routes,
        HttpMethod method,
        string controllerPath,
        string? actionPath,
        Type controllerType,
        MethodInfo action)
    {
        var actionPart = (actionPath ?? "").Trim('/');
        var pathParts = new[] { controllerPath, actionPart }.Where(p => !string.IsNullOrEmpty(p));
        var pathTemplate = pathParts.Any() ? "/" + string.Join("/", pathParts) : "/";

        routes.Add(new RouteEntry
        {
            Method = method,
            PathTemplate = pathTemplate,
            ControllerType = controllerType,
            Action = action
        });
    }
}
