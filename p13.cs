// Write a program to calculate compound interest. 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pro1
{
    internal class p13
    {
        static void Main(string[] args)
        {
            double p, r, t, ci;

            Console.Write("Enter Principal Amount: ");
            p = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter Rate: ");
            r = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter Time: ");
            t = Convert.ToDouble(Console.ReadLine());

            ci = p * Math.Pow((1 + r / 100), t) - p;

            Console.WriteLine("Compound Interest = " + ci);
        }
    }
}
