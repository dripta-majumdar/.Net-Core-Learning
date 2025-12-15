using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TCPServerExample
{
    public class TCPServer
    {
        public static void main(string[] args)
        {
            TcpListener listener = new TcpListener(System.Net.IPAddress.Any, 5000);
            listener.Start();
            Console.WriteLine("Server started, waiting for connections...");

            TcpClient client = listener.AcceptTcpClient();
            Console.WriteLine("Client connected.");

            NetworkStream stream = client.GetStream();

            byte[] buffer = new byte[1024];
            int bytesRead = stream.Read(buffer, 0, buffer.Length);
            string message = Encoding.UTF8.GetString(buffer, 0, bytesRead); 

            Console.WriteLine("Client says: " + message);

            stream.Close();
            client.Close();
            listener.Stop();

        }
    }
}
