using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TCPClientExample
{
    public class TCPClient
    {
        public static void Main(string[] args)
        {
            TcpClient client = new TcpClient("127.0.0.1", 5000);

            NetworkStream ns = client.GetStream();

            // SEND message
            string msg = "Hello Server!";
            byte[] data = Encoding.UTF8.GetBytes(msg);
            ns.Write(data, 0, data.Length);

            // READ response
            byte[] buffer = new byte[1024];
            int bytesRead = ns.Read(buffer, 0, buffer.Length);
            string serverResponse = Encoding.UTF8.GetString(buffer, 0, bytesRead);

            Console.WriteLine("Server says: " + serverResponse);

            ns.Close();
            client.Close();

        }
    }
}
