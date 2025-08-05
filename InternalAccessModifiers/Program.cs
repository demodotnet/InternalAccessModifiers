using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternalAccessModifiers
{
    /*
     * IF we declare class or class members access modifiers as internal
     * which can be accessed by all the classes of current project.
     */
  public  class class1
    {
        internal int a = 10;
        public void Method1()
        {
            Console.WriteLine("value of a under method 1 is " + a);
        }
    }
    class class2
    {
        class1 obj = new class1();
        public void Method2()
        {
            Console.WriteLine("value of under method 2 is " + obj.a);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            class1 c1= new class1();
            Console.WriteLine("main method value is " + c1.a);
            c1.Method1();
            class2 c2= new class2();
            c2.Method2();
        }
    }
}
