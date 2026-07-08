using System;

public class BankAccountApp
{
    public static void Run()
    {
        BankAccount account = new BankAccount();

        while (true)
        {
            Console.WriteLine("\n--- Bank Menu ---");
            Console.WriteLine("1. Deposit");
            Console.WriteLine("2. Withdraw");
            Console.WriteLine("3. Check Balance");
            Console.WriteLine("4. Exit");

            Console.Write("Choose option: ");
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Enter amount: ");
                    double d = double.Parse(Console.ReadLine());
                    account.Deposit(d);
                    break;

                case 2:
                    Console.Write("Enter amount: ");
                    double w = double.Parse(Console.ReadLine());
                    account.Withdraw(w);
                    break;

                case 3:
                    Console.WriteLine("Current Balance = " + account.GetBalance());
                    break;

                case 4:
                    return;

                default:
                    Console.WriteLine("Invalid choice");
                    break;
            }
        }
    }
}