using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIS140GPS
{
    public class DemoServiceOne : IDemoService,IPractice
    {
        public void LogMessage(string message)
        {
            Console.WriteLine($"DemoServiceOne: {message}");
        }

        public void ShowPracticeMessage(string message)
        {
            throw new NotImplementedException();
        }
    }
}
