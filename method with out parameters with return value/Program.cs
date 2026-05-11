using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace method_with_out_parameters_with_return_value
{
    public class MyClass
    {
        public int Sum()
        {
            int a=10,b=20;
            int c = a + b;
            return c;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            MyClass myClass = new MyClass();
            int result=myClass.Sum();
            Console.WriteLine("The return result is :"+result);

        }
    }
}
