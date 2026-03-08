var server = new HttpServer(4221);

server.AddMiddleware(new LoggerMiddleware()); // ASP.NET-style middleware pipeline

server.Run(args);
