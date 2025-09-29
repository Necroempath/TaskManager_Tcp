using System.Net;
using System.Net.Sockets;
using System.Text.Json;

namespace TaskManager_ClientSide;

class Program
{
    static void Main(string[] args)
    {
        IPAddress ip = IPAddress.Loopback;
        var port = 27001;

        var TcpClient = new TcpClient();
        TcpClient.Connect(ip, port);

        
        var stream = TcpClient.GetStream();

        var br = new BinaryReader(stream);
        var bw = new BinaryWriter(stream);

        Command command = null;

        string response = null;
        
        string str = default;

        while (true)
        {
            Console.WriteLine("Write command name or HELP");
            str = Console.ReadLine().ToUpper();

            if (str == "HELP")
            {
                Console.WriteLine("\nCommand list:");
                Console.WriteLine(Command.ProcessList);
                Console.WriteLine(Command.Run + "<process_name>");
                Console.WriteLine(Command.Kill + "<process_name>");
                Console.ReadKey();
                Console.Clear();
                
                continue;
            }

            var input = str.Split(' ');

            switch (input[0])
            {
                case Command.ProcessList:
                    command = new() { Text = input[0] };
                    bw.Write(JsonSerializer.Serialize(command));
                    response = br.ReadString();
                    var processList = JsonSerializer.Deserialize<List<string>>(response);
                    processList.ForEach(p=> {Console.WriteLine($"\t{p}");});
                    break;
                case Command.Run:
                    if (input.Length < 2)
                    {
                        Console.WriteLine("\nError. Missing argument");
                        continue;
                    }
                    
                    command = new() { Text = input[0], Param = input[1] };
                    bw.Write(JsonSerializer.Serialize(command));
                    response = br.ReadString();
                    Console.WriteLine(response);
                    break;
                case Command.Kill:
                    if (input.Length < 2)
                    {
                        Console.WriteLine("\nError. Missing argument");
                        continue;
                    }
                    command = new() { Text = input[0], Param = input[1] };
                    bw.Write(JsonSerializer.Serialize(command));
                    response = br.ReadString();
                    Console.WriteLine(response);
                    break;
            }

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();
        }
    }
}