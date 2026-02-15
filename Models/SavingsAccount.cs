using System;

namespace Assignment2.Models
{
    public class SavingsAccount : BankAccount
    {
        private const decimal MinBalance = 1000;

        public SavingsAccount(string accNo, string holder, decimal initial)
            : base(accNo, holder, initial) { }

        public override void Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Invalid amount");

            if (GetBalance() - amount < MinBalance)
                throw new InvalidOperationException("Minimum balance rule violated");

            Deduct(amount);
        }
    }
}
