using System;

class Program
{
    static void Main()
    {
        int choice;

        do
        {
            Console.WriteLine("\n ASSIGNMENT MENU ");
            Console.WriteLine("1. Count Duplicate Elements");
            Console.WriteLine("2. Check Eligibility");
            Console.WriteLine("3. Electricity Bill");
            Console.WriteLine("0. Exit");

            Console.Write("Enter choice: ");
            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    DuplicateCount.Run();
                    break;

                case 2:
                    Eligibility.Run();
                    break;

                case 3:
                    ElectricityBill.Run();
                    break;

                case 0:
                    Console.WriteLine("Exiting...");
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }

        } while (choice != 0);
    }
}