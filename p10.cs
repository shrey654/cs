//Write a program to calculate the area of a circle. 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pro1
{
    internal class p10
    {
        static void Main(string[] args)
        {
            double r, area;

            Console.Write("Enter Radius: ");
            r = Convert.ToDouble(Console.ReadLine());

            area = 3.14 * r * r;

            Console.WriteLine("Area of Circle = " + area);
        }
    }
}
