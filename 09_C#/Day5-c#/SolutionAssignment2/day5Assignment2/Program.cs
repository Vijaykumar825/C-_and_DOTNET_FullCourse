using System;

class Program
{
    static void Main()
    {
        BankAccount account = new BankAccount();

        Console.Write("Enter Deposit Amount: ");
        double deposit = double.Parse(Console.ReadLine());

        account.Deposit(deposit);

        Console.Write("Enter Withdraw Amount: ");
        double withdraw = double.Parse(Console.ReadLine());

        account.Withdraw(withdraw);

        Console.WriteLine("Current Balance = " + account.GetBalance());
    }
}