//Write a program to calculate the formula (c+d)*(g+h). 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pro1
{
    internal class p12
    {
        static void Main(string[] args)
        {
            int c = 10;
            int d = 20;
            int g = 30;
            int h = 40;

            int result = (c + d) * (g + h);

            Console.WriteLine("Result = " + result);
        }
    }
}
