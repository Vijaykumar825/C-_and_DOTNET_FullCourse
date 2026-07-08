using System;

class BankAccount
{
    private int accountNumber;
    private double balance;

    public int AccountNumber
    {
        get { return accountNumber; }
        set { accountNumber = value; }
    }

    public double Balance
    {
        get { return balance; }
        private set { balance = value; }
    }

    public void Deposit(double amount)
    {
        if (amount > 0)
            balance += amount;
        else
            Console.WriteLine("Invalid Deposit Amount");
    }

    public void Withdraw(double amount)
    {
        if (amount > balance)
            Console.WriteLine("Insufficient Balance");
        else if (amount <= 0)
            Console.WriteLine("Invalid Withdraw Amount");
        else
            balance -= amount;
    }
}

class BankAccountDemo
{
    public static void Run()
    {
        BankAccount acc = new BankAccount();

        Console.Write("Enter Account Number: ");
        acc.AccountNumber = int.Parse(Console.ReadLine());

        Console.Write("Deposit Amount: ");
        double d = double.Parse(Console.ReadLine());
        acc.Deposit(d);

        Console.Write("Withdraw Amount: ");
        double w = double.Parse(Console.ReadLine());
        acc.Withdraw(w);

        Console.WriteLine("Current Balance = " + acc.Balance);
    }
}