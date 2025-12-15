using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIS140GPS
{
    public class DemoServiceTwo : IDemoService
    {
        public void LogMessage(string message)
        {
            Console.WriteLine($"DemoServiceTwo: {message}");    
            Console.WriteLine(message);
        }
    }
}
