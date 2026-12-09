namespace OOPPrinciples
{
    public class BankAccount
    {
        private string accountNumber;
        private double balance;

        public BankAccount(string accountNumber, double openingBalance)
        {
            this.accountNumber = accountNumber;

            if (openingBalance <= 0)
            {
                Console.WriteLine("Opening balance must be positive. Setting balance to 0.");
                balance = 0;
            }
            else
            {
                balance = openingBalance;
            }
        }

        public string AccountNumber
        {
            get { return accountNumber; }
        }

        public double Balance
        {
            get { return balance; }
            private set
            {
                if (value <= 0)
                {
                    Console.WriteLine("Rejected: balance cannot be negative or zero.");
                }
                else
                {
                    balance = value;
                }
            }
        }

        public void Deposit(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Deposit rejected: amount must be positive.");
                return;
            }

            balance = balance + amount;
            Console.WriteLine($"Deposited {amount:C}. New balance: {balance:C}");
        }

        public void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdrawal rejected: amount must be positive.");
                return;
            }

            if (amount > balance)
            {
                Console.WriteLine("Withdrawal rejected: insufficient funds.");
                return;
            }

            balance = balance - amount;
            Console.WriteLine($"Withdrew {amount:C}. New balance: {balance:C}");
        }
    }
}
