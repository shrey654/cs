/* Write a program to create a banking application using the switch statement with the following options: Balance Check, 
Withdraw, Deposit, Exit. */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pro1
{
    internal class p31
    {
        static void Main(string[] args)
        {
            double balance = 5000;
            double amount;
            int choice;

            Console.WriteLine("===== BANKING APPLICATION =====");

            Console.WriteLine("1. Balance Check");
            Console.WriteLine("2. Withdraw");
            Console.WriteLine("3. Deposit");
            Console.WriteLine("4. Exit");

            Console.Write("Enter Your Choice: ");
            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.WriteLine("Your Balance = " + balance);
                    break;

                case 2:
                    Console.Write("Enter Withdraw Amount: ");
                    amount = Convert.ToDouble(Console.ReadLine());

                    if (amount > 0 && amount <= balance)
                    {
                        balance = balance - amount;
                        Console.WriteLine("Withdraw Successful");
                        Console.WriteLine("Remaining Balance = " + balance);
                    }
                    else
                    {
                        Console.WriteLine("Invalid Amount or Insufficient Balance");
                    }
                    break;

                case 3:
                    Console.Write("Enter Deposit Amount: ");
                    amount = Convert.ToDouble(Console.ReadLine());

                    if (amount > 0)
                    {
                        balance = balance + amount;
                        Console.WriteLine("Deposit Successful");
                        Console.WriteLine("Total Balance = " + balance);
                    }
                    else
                    {
                        Console.WriteLine("Invalid Deposit Amount");
                    }
                    break;

                case 4:
                    Console.WriteLine("Thank You For Using Our Bank");
                    break;

                default:
                    Console.WriteLine("Invalid Choice");
                    break;
            }
        }
    }
}
