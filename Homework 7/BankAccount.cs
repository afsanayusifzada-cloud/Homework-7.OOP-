class BankAccount
{
    public string AccountNumber;
    public string OwnerName;
    public decimal Balance;

    public BankAccount(string accountNumber, string ownerName, decimal balance)
    {
        AccountNumber = accountNumber;
        OwnerName = ownerName;
        Balance = balance;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Error: deposit amount must be greater than zero.");
        }
        else
        {
            Balance = Balance + amount;
        }
    }

    public void Withdraw(decimal amount)
    {
        if (amount < 0)
        {
            Console.WriteLine("Error: withdrawal amount cannot be negative.");
        }
        else if (amount > Balance)
        {
            Console.WriteLine("Error: not enough money.");
        }
        else
        {
            Balance = Balance - amount;
        }
    }

    public void ShowBalance()
    {
        Console.WriteLine("Account number: " + AccountNumber);
        Console.WriteLine("Owner name: " + OwnerName);
        Console.WriteLine("Balance: " + Balance);
        Console.WriteLine();
    }
}
