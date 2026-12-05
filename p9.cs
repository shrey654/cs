// Write a program to calculate simple interest. 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pro1
{
    internal class p9
    {
        static void Main(string[] args)
        {
            double p, r, t, si;

            Console.Write("Enter Principal Amount: ");
            p = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter Rate: ");
            r = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter Time: ");
            t = Convert.ToDouble(Console.ReadLine());

            si = (p * r * t) / 100;

            Console.WriteLine("Simple Interest = " + si);
        }
    }
}
