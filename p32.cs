// Write a program to input a character and check whether it is a vowel or consonant using the switch statement. 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pro1
{
    internal class p32
    {
        static void Main(string[] args)
        {
            char ch;

            Console.Write("Enter Any Character: ");
            ch = Convert.ToChar(Console.ReadLine().ToLower());

            switch (ch)
            {
                case 'a':
                case 'e':
                case 'i':
                case 'o':
                case 'u':
                    Console.WriteLine("Character is Vowel");
                    break;

                default:
                    if (ch >= 'a' && ch <= 'z')
                    {
                        Console.WriteLine("Character is Consonant");
                    }
                    else
                    {
                        Console.WriteLine("Invalid Character");
                    }
                    break;
            }
        }
    }
}
