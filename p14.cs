// Write a program to swap two numbers using a third variable. 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pro1
{
    internal class p14
    {
        static void Main(string[] args)
        {
            int a = 10;
            int b = 20;
            int temp;

            Console.WriteLine("Before Swapping:");
            Console.WriteLine("A = " + a);
            Console.WriteLine("B = " + b);

            temp = a;
            a = b;
            b = temp;

            Console.WriteLine("After Swapping:");
            Console.WriteLine("A = " + a);
            Console.WriteLine("B = " + b);
        }
    }
}
