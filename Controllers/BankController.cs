using Assignment2.Models;
using Assignment2.Services;
using Assignment2.Views;
using System;

namespace Assignment2.Controllers
{
    public class BankController
    {
        private readonly BankAccount _account;
        private readonly INotificationService _notification;


        public BankController(BankAccount account, INotificationService notification)
        {
            _account = account;
            _notification = notification;
        }

        public void Start()
        {
            while (true)
            {
                BankView.ShowMenu();
                var choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            var dep = BankView.ReadAmount();
                            _account.Deposit(dep);
                            _notification.Send($"Deposited {dep}");
                            break;

                        case "2":
                            var wd = BankView.ReadAmount();
                            _account.Withdraw(wd);
                            _notification.Send($"Withdrawn {wd}");
                            break;

                        case "3":
                            Console.WriteLine($"Balance: {_account.GetBalance()}");
                            break;

                        case "4":
                            return;

                        default:
                            Console.WriteLine("Invalid option");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
    }
}
