//Write a program to input a year and check whether it is a leap year or not (using if-else). 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pro1
{
    internal class p21
    {
        static void Main(string[] args)
        {
            int year;

            Console.Write("Enter Year: ");
            year = Convert.ToInt32(Console.ReadLine());

            if (year % 400 == 0 || (year % 4 == 0 && year % 100 != 0))
            {
                Console.WriteLine("It is a Leap Year");
            }
            else
            {
                Console.WriteLine("It is Not a Leap Year");
            }
        }
    }
}
