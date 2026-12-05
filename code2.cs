using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace pro1
{
    internal class code2
    {
        static void Main(string[] args)
        {
            int number = 4;
            switch(number)
            {
                case 1:
                    Console.WriteLine("Number is 1");
                    break;
                case 2:
                    Console.WriteLine("Number is 2");
                    break;
                case 3:
                    Console.WriteLine("Number is 3");
                    break;
                case 4:
                    Console.WriteLine("Number is 4");
                    break;
                default:
                    Console.WriteLine("Number is not between 1 and 4");
                    break;
            }


        }
    }
}
