using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Learning
{
    internal class Practice1
    {
        //Console.WriteLine("Enter your name: "); ----->> Remember that, statements like Console.WriteLine cannot be directly placed in the class body. Need to always put inside any method/constructor .
        public string name= Console.ReadLine();
        //Console.WriteLine("Enter your company name: ");
        public string company=Console.ReadLine();
        public void DisplayDetails()
        {
            Console.WriteLine("Name is: " + name);
            Console.WriteLine("Company is: " + company);
        }

        public static void Main(String[] args)
        {
            Practice1 obj1 = new Practice1();
            obj1.DisplayDetails();
        }
    }
}
