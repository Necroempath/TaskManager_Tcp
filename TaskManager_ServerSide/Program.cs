using System.Net;
using System.Net.Sockets;

namespace TaskManager_ServerSide;

class Program
{
    static void Main(string[] args)
    {
        var ip = IPAddress.Loopback;
        var port = 27001;
        
        var listener = new TcpListener(ip, port);
        listener.Start();

        while (true)
        {
            var client = listener.AcceptTcpClient(); 
            var stream = client.GetStream();
            var br = new BinaryReader(stream);
            var bw = new BinaryWriter(stream);
            
            
        }
    }
}