namespace Assignment2.Models
{
    public abstract class BankAccount
    {
        public string AccountNumber { get; }
        public string HolderName { get; }

        protected decimal Balance { get; private set; }

        protected BankAccount(string accNo, string holder, decimal initialBalance)
        {
            AccountNumber = accNo;
            HolderName = holder;
            Balance = initialBalance;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Invalid deposit amount");

            Balance += amount;
        }

        public abstract void Withdraw(decimal amount);

        public decimal GetBalance() => Balance;

        protected void Deduct(decimal amount)
        {
            Balance -= amount;
        }
    }
}
