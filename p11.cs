//Write a program to calculate the area of a triangle. 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pro1
{
    internal class p11
    {
        static void Main(string[] args)
        {
            double b, h, area;

            Console.Write("Enter Base: ");
            b = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter Height: ");
            h = Convert.ToDouble(Console.ReadLine());

            area = (b * h) / 2;

            Console.WriteLine("Area of Triangle = " + area);
        }
    }
}
