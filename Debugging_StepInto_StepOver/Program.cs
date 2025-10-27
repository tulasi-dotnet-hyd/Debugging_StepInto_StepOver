using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Debugging_StepInto_StepOver
{
    internal class Program
    {   
        public static void Add(int n1,int n2)
        {
            int sum=n1 + n2;
            Console.WriteLine("Sum is:"+sum);
        }
        public static void Subtract(int n1,int n2)
        {
            int diff=n1 - n2;
            Console.WriteLine("Difference is:" + diff);
        }
        static void Main(string[] args)
        {
            int n1,n2;
            Console.WriteLine("Enter n1 :");
            n1=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter n2:");
            n2=Convert.ToInt32(Console.ReadLine());
            Add(n1,n2);
            Subtract(n1,n2);
        }
    }
}
