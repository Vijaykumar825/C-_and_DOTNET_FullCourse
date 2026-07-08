using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Choose Program");
        Console.WriteLine("1 - Bank Account");
        Console.WriteLine("2 - Employee Salary");
        Console.WriteLine("3 - Shopping Cart");
        Console.WriteLine("4 - Vehicle Rental");

        int choice = int.Parse(Console.ReadLine());

        switch (choice)
        {
            case 1:
                BankAccountDemo.Run();
                break;

            case 2:
                EmployeeDemo.Run();
                break;

            case 3:
                ProductDemo.Run();
                break;

            case 4:
                VehicleDemo.Run();
                break;

            default:
                Console.WriteLine("Invalid Choice");
                break;
        }
    }
}