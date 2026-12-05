//Write a program to swap two numbers without using a third variable (using arithmetic operators). 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pro1
{
    internal class p15
    {
        static void Main(string[] args)
        {
            int a = 10;
            int b = 20;

            Console.WriteLine("Before Swapping:");
            Console.WriteLine("A = " + a);
            Console.WriteLine("B = " + b);

            a = a + b;
            b = a - b;
            a = a - b;

            Console.WriteLine("After Swapping:");
            Console.WriteLine("A = " + a);
            Console.WriteLine("B = " + b);
        }
    }
}
