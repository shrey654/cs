// Write a program to use arithmetic operators (+, -, *, /, %). 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pro1
{
    internal class p4
    {
        static void Main(string[] args)
        {
            int a = 20;
            int b = 10;

            Console.WriteLine("Addition = " + (a + b));
            Console.WriteLine("Subtraction = " + (a - b));
            Console.WriteLine("Multiplication = " + (a * b));
            Console.WriteLine("Division = " + (a / b));
            Console.WriteLine("Modulus = " + (a % b));
        }
    }
}
