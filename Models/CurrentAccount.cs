using System;

namespace Assignment2.Models
{
    public class CurrentAccount : BankAccount
    {
        private const decimal OverdraftLimit = 5000;

        public CurrentAccount(string accNo, string holder, decimal initial)
            : base(accNo, holder, initial) { }

        public override void Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Invalid amount");

            if (GetBalance() - amount < -OverdraftLimit)
                throw new InvalidOperationException("Overdraft limit exceeded");

            Deduct(amount);
        }
    }
}
