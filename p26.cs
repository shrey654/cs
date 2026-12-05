// Write a program to input three numbers and print the minimum number (using else-if). 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pro1
{
    internal class p26
    {
        static void Main(string[] args)
        {
            int a, b, c;

            Console.Write("Enter First Number: ");
            a = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Second Number: ");
            b = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Third Number: ");
            c = Convert.ToInt32(Console.ReadLine());

            if (a <= b && a <= c)
            {
                Console.WriteLine("Minimum Number = " + a);
            }
            else if (b <= a && b <= c)
            {
                Console.WriteLine("Minimum Number = " + b);
            }
            else
            {
                Console.WriteLine("Minimum Number = " + c);
            }
        }
    }
}
