// Write a program to input a character and check whether it is a vowel or consonant (using if-else). 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pro1
{
    internal class p22
    {
        static void Main(string[] args)
        {
            char ch;

            Console.Write("Enter Any Character: ");
            ch = Convert.ToChar(Console.ReadLine());

            if (ch == 'a' || ch == 'e' || ch == 'i' ||
                ch == 'o' || ch == 'u' ||
                ch == 'A' || ch == 'E' || ch == 'I' ||
                ch == 'O' || ch == 'U')
            {
                Console.WriteLine("Character is Vowel");
            }
            else if ((ch >= 'a' && ch <= 'z') ||
                     (ch >= 'A' && ch <= 'Z'))
            {
                Console.WriteLine("Character is Consonant");
            }
            else
            {
                Console.WriteLine("Invalid Character");
            }
        }
    }
}
