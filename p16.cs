//Decision-Making Statements:
//Write a program to input age and check whether the age is greater than 18 (using only if).
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pro1
{
    internal class p16
    {
        static void Main(string[] args)
        {
            int age;

            Console.Write("Enter Your Age: ");
            age = Convert.ToInt32(Console.ReadLine());

            if (age > 18)
            {
                Console.WriteLine("Age is Greater Than 18");
            }
        }
    }
}
