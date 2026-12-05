// Write a program to input two numbers and print the maximum number (using if-else). 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pro1
{
    internal class p18
    {

        static void Main(string[] args)
        {
            int a, b;

            Console.Write("Enter First Number: ");
            a = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Second Number: ");
            b = Convert.ToInt32(Console.ReadLine());

            if (a > b)
            {
                Console.WriteLine("Maximum Number = " + a);
            }
            else
            {
                Console.WriteLine("Maximum Number = " + b);
            }
        }
    }
}
