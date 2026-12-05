//Write a program to input two numbers and print their squares and cubes. 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pro1
{
    internal class p8
    {
        static void Main(string[] args)
        {
            int a, b;

            Console.Write("Enter First Number: ");
            a = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Second Number: ");
            b = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Square of A = " + (a * a));
            Console.WriteLine("Cube of A = " + (a * a * a));

            Console.WriteLine("Square of B = " + (b * b));
            Console.WriteLine("Cube of B = " + (b * b * b));
        }
    }
}
