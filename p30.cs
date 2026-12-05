/* Write a program to input two numbers and perform addition, subtraction, multiplication, and division using the switch 
statement. */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pro1
{
    internal class p30
    {
        static void Main(string[] args)
        {
            double a, b;
            char op;

            Console.Write("Enter First Number: ");
            a = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter Second Number: ");
            b = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Select Operator (+, -, *, /)");
            Console.Write("Enter Operator: ");
            op = Convert.ToChar(Console.ReadLine());

            switch (op)
            {
                case '+':
                    Console.WriteLine("Addition = " + (a + b));
                    break;

                case '-':
                    Console.WriteLine("Subtraction = " + (a - b));
                    break;

                case '*':
                    Console.WriteLine("Multiplication = " + (a * b));
                    break;

                case '/':
                    if (b != 0)
                    {
                        Console.WriteLine("Division = " + (a / b));
                    }
                    else
                    {
                        Console.WriteLine("Cannot Divide By Zero");
                    }
                    break;

                default:
                    Console.WriteLine("Invalid Operator");
                    break;
            }
        }
    }
}
