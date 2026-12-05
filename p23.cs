// Write a program to convert a lowercase character into uppercase or an uppercase character into lowercas     
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pro1
{
    internal class p23
    {
        static void Main(string[] args)
        {
            char ch;

            Console.Write("Enter Any Character: ");
            ch = Convert.ToChar(Console.ReadLine());

            if (ch >= 'a' && ch <= 'z')
            {
                ch = Char.ToUpper(ch);
                Console.WriteLine("Uppercase Character = " + ch);
            }
            else if (ch >= 'A' && ch <= 'Z')
            {
                ch = Char.ToLower(ch);
                Console.WriteLine("Lowercase Character = " + ch);
            }
            else
            {
                Console.WriteLine("Invalid Character");
            }
        }
    }
}
