using Assignment2.Controllers;
using Assignment2.Models;
using Assignment2.Services;

class Program
{
    static void Main()
    {
        BankAccount account = new SavingsAccount(
            "SB1001",
            "Jaskaran",
            5000
        );

        INotificationService notification =
            new EmailNotificationService(); // or SmsNotificationService

        var controller = new BankController(account, notification);
        // BankController controller = new BankController();
        controller.Start();
        // BankController
        // BankController.Start();
    }
}
