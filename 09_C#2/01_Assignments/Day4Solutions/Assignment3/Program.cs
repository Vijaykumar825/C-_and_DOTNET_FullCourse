
using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n===== MAIN MENU =====");
            Console.WriteLine("1. Bank Account (Properties)");
            Console.WriteLine("2. Employee Salary System");
            Console.WriteLine("3. Shopping Cart System");
            Console.WriteLine("4. Vehicle Rental System");
            Console.WriteLine("5. Exit");

            Console.Write("Choose option: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid input");
                continue;
            }

            switch (choice)
            {
                case 1:
                    BankAccountWithProperties acc = new BankAccountWithProperties();
                    acc.AccountNumber = "123";

                    acc.Deposit(5000);
                    acc.Withdraw(2000);
                    break;

                case 2:
                    EmployeeApp.Run();
                    break;

                case 3:
                    ShoppingCartApp.Run();
                    break;

                case 4:
                    VehicleRentalApp.Run();
                    break;

                case 5:
                    return;

                default:
                    Console.WriteLine("Invalid choice");
                    break;
            }
        }
    }
}