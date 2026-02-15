using System;

namespace Assignment2.Views
{
    public static class BankView
    {
        public static void ShowMenu()
        {
            Console.WriteLine("\n1. Deposit");
            Console.WriteLine("2. Withdraw");
            Console.WriteLine("3. Check Balance");
            Console.WriteLine("4. Exit");
            Console.Write("Choose: ");
        }

        public static decimal ReadAmount()
        {
            Console.Write("Enter amount: ");
            return Convert.ToDecimal(Console.ReadLine());
        }
    }
}
