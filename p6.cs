// Write a program to use increment and decrement operators (Prefix: ++a, --a; Postfix: a++, a--). 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pro1
{
    internal class p6
    {
        static void Main(string[] args)
        {
            int a = 10;

            Console.WriteLine("Original Value = " + a);

            Console.WriteLine("Prefix Increment = " + (++a));
            Console.WriteLine("Prefix Decrement = " + (--a));

            Console.WriteLine("Postfix Increment = " + (a++));
            Console.WriteLine("After Increment = " + a);

            Console.WriteLine("Postfix Decrement = " + (a--));
            Console.WriteLine("After Decrement = " + a);
        }
    }
}
