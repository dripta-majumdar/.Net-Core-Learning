using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Learning
{
    internal class Animal
    {
        public virtual void Display()
        {
            Console.WriteLine("In polymorphism overriding is possible");
        }
    }
    class DerivedPolymorphism : Animal
    {
        public override void Display()
        {
            Console.WriteLine("Dervide class 1 method called");
        }
    }
    class DerivedPloymorphsim2 : Animal
    {
        public override void Display()
        {
            Console.WriteLine("Derived class 2 method called");
        }
    }

    internal class Polymorphism
    {
        public static void Main(string[] args)
        {
            Animal obj1 = new DerivedPolymorphism();
            obj1.Display();
            Animal obj2 = new DerivedPloymorphsim2();
            obj2.Display();
        }
    }

}
