using System;

public class BankAccount
{
    private double balance; // 🔒 private = protected data

    public void Deposit(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Invalid deposit amount");
            return;
        }

        balance += amount;
        Console.WriteLine($"Deposited: {amount}");
    }

    public void Withdraw(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Invalid withdrawal amount");
            return;
        }

        if (amount > balance)
        {
            Console.WriteLine("Insufficient balance");
            return;
        }

        balance -= amount;
        Console.WriteLine($"Withdrawn: {amount}");
    }

    public double GetBalance()
    {
        return balance;
    }
}