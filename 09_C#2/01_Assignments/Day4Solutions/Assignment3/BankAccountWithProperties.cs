using System;

public class BankAccountWithProperties
{
    private string accountNumber;
    private double balance;

    public string AccountNumber
    {
        get { return accountNumber; }
        set { accountNumber = value; }
    }

    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value >= 0)
                balance = value;
        }
    }

    public void Deposit(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Invalid deposit");
            return;
        }

        Balance += amount;
        Console.WriteLine("Balance = " + Balance);
    }

    public void Withdraw(double amount)
    {
        if (amount <= Balance)
        {
            Balance -= amount;
            Console.WriteLine("Balance = " + Balance);
        }
        else
        {
            Console.WriteLine("Insufficient balance");
        }
    }
}