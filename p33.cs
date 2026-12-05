//Write a program to use the goto statement with a label. 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pro1
{
    internal class p33
    {
        static void Main(string[] args)
        {
            int num = 1;

        start:

            Console.WriteLine("Number = " + num);

            num++;

            if (num <= 5)
            {
                goto start;
            }

            Console.WriteLine("Program Completed");
        }
    }
}
   
