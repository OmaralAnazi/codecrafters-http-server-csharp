using codecrafters_http_server.src;

var server = new HttpServer(4221);
server.AddMiddleware(new LoggerMiddleware());
server.Run(args);
