//Write a program to input the age of a student and check whether the age is less than 21 or greater than or equal to 21 
//(using if-else). 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pro1
{
    internal class p17
    {
        static void Main(string[] args)
        {
            int age;

            Console.Write("Enter Your Age: ");
            age = Convert.ToInt32(Console.ReadLine());

            if (age < 21)
            {
                Console.WriteLine("Age is Less Than 21");
            }
            else
            {
                Console.WriteLine("Age is Greater Than or Equal to 21");
            }
        }
    }
}
