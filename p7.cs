// Write a program to use the conditional (ternary) operator. 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pro1
{
    internal class p7
    {
        static void Main(string[] args)
        {
            int a = 10;
            int b = 20;

            string result = (a > b) ? "A is Greater" : "B is Greater";

            Console.WriteLine(result);
        }
    }
}
