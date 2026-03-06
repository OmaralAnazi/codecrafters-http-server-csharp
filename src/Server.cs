using System.Net;
using System.Net.Sockets;
using codecrafters_http_server;

TcpListener server = new TcpListener(IPAddress.Any, 4221);
server.Start();

while (true)
{
    var socket = server.AcceptSocket(); // wait for client
    _ = Task.Run(() => ClientHandler.HandleRequestAsync(socket, args));
}
