using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Learning
{
    internal class GetterSetter
    {
        private string name;
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public static void Main(string[] args)
        {
            GetterSetter obj = new GetterSetter();
            obj.Name = "Dripta Majumdar";
            Console.WriteLine("Name is: " + obj.Name);
        }
    }
}
