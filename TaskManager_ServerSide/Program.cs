using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;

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

            while (true)
            {
                var input = br.ReadString();
                Command command = JsonSerializer.Deserialize<Command>(input)!;
                Process? process;
                
                switch (command.Text)
                {
                    case Command.ProcessList:
                        var processesNames = Process.GetProcesses().Select(process => process.ProcessName);
                        bw.Write(JsonSerializer.Serialize(processesNames));
                        break;
                    
                    case Command.Run:
                        try
                        {
                            Process.Start(command.Param!);
                            bw.Write($"Command {command.Param} has been started.");
                        }
                        catch
                        {
                            bw.Write($"Invalid process name {command.Param!}");
                        }
                     
                        break;
                    
                    case Command.Kill:
                        process = Process.GetProcessesByName(command.Param!).FirstOrDefault();
                        
                        if (process != null)
                        {
                            process.Kill();
                            bw.Write($"Process {command.Param!} has been killed");
                        }
                        else
                        {
                            bw.Write($"Invalid process name {command.Param!}");
                        }
                        
                        break;
                }
            }
        }
    }
}