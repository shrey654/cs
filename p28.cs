//Switch Case Statements  :
/*Write a program to create a General Knowledge (G.K.) test using the switch statement. Question: Who developed C#? A. 
Ken Thompson  B.Anders Hejlsberg  C. Dennis Ritchie  D. James Gosling.*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pro1
{
    internal class p28
    {
        static void Main(string[] args)
        {
            char ans;

            Console.WriteLine("===== G.K. TEST =====");
            Console.WriteLine("Who developed C#?");
            Console.WriteLine("A. Ken Thompson");
            Console.WriteLine("B. Anders Hejlsberg");
            Console.WriteLine("C. Dennis Ritchie");
            Console.WriteLine("D. James Gosling");

            Console.Write("Enter Your Answer (A/B/C/D): ");
            ans = Convert.ToChar(Console.ReadLine().ToUpper());

            switch (ans)
            {
                case 'A':
                    Console.WriteLine("Wrong Answer");
                    break;

                case 'B':
                    Console.WriteLine("Correct Answer!");
                    break;

                case 'C':
                    Console.WriteLine("Wrong Answer");
                    break;

                case 'D':
                    Console.WriteLine("Wrong Answer");
                    break;

                default:
                    Console.WriteLine("Invalid Option");
                    break;
            }
        }
    }
}
