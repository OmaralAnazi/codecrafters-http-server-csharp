# HTTP Server (C#)

A side project for learning: building an HTTP/1.1 server from scratch using TCP primitives. Guided by the [CodeCrafters "Build Your Own HTTP Server" course](https://app.codecrafters.io/courses/http-server/overview).

## What I Built

- **TCP server** that binds to a port and accepts connections
- **HTTP parsing**: request line, headers, body
- **Controller-based routing**: ASP.NET-style attributes (`[Controller]`, `[HttpGet]`, `[HttpPost]`) + reflection
- **Routes**: `/`, `/echo/{text}`, `/user-agent`, `/files/{filename}` (GET/POST)
- **Concurrent connections** via `Task.Run` per socket
- **Persistent connections** (keep-alive) until `Connection: close`
- **Middleware pipeline** (ASP.NET-style `Use()` pattern with `next`)
- **Global error handling** with 500 response
- **Gzip compression** via `Accept-Encoding`
- **Binary response body** support (`BodyBytes`) for compressed/file responses

## What I Learned

- **TCP sockets**: `TcpListener`, `AcceptSocket`, `ReceiveAsync`, `SendAsync`
- **HTTP protocol**: request line, headers, body; status codes; `Content-Length`, `Content-Encoding`, `Connection`
- **Pipeline pattern**: inside-out chain, each middleware receives `next`
- **Controller pattern**: route table, path matching (`{param}`), controller invocation via reflection
- **Separation of concerns**: handler sets response; pipeline sends; middlewares log/transform

## Code Structure

```
src/
├── Server.cs                 # Entry point; creates HttpServer, adds middleware, runs
├── GlobalUsings.cs           # Global usings for cross-folder types
├── Http/
│   ├── HttpRequest.cs        # Parses raw request (method, target, headers, body)
│   ├── HttpResponse.cs       # Status, headers, Body or BodyBytes (binary)
│   ├── HttpContext.cs        # Request + Response + Args per request
│   └── HttpMethods.cs        # GET, POST, etc.
├── Routing/
│   ├── RouteTable.cs         # RouteEntry, RouteMatch; FindRoute; path matching with {param}
│   ├── RouteBuilder.cs       # Scans assembly for IController; builds route table from attributes
│   └── ControllerHandler.cs  # Route matching, controller invocation, gzip compression
├── Controllers/
│   ├── ControllerBase.cs     # IController + ControllerBase (Context injection)
│   ├── ControllerAttributes.cs  # [Controller], [HttpGet], [HttpPost]
│   ├── HomeController.cs
│   ├── EchoController.cs
│   ├── UserAgentController.cs
│   └── FilesController.cs
├── Middleware/
│   ├── IMiddleware.cs
│   └── LoggerMiddleware.cs
├── Pipeline/
│   └── HttpRequestPipeline.cs  # CreateContext → BuildChain → Run; persistent connections
└── Server/
    └── HttpServer.cs         # TcpListener, accept loop, Task.Run per connection
```

**Flow:** `HttpServer.Run` → accept socket → `HttpRequestPipeline.RunAsync` (loop: receive → build chain → run pipeline → send). Pipeline built inside-out: `ControllerHandler` core; each middleware wraps rest (`next` param). `ControllerHandler` matches route via `RouteTable.FindRoute`, invokes controller, sets response.

## Run

```sh
dotnet run --directory <directory>   # e.g. 'dotnet run --directory /tmp' for /files endpoint
```

Server listens on port `4221`.
