using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n MAIN MENU ");
            Console.WriteLine("1. Student Grade Evaluator");
            Console.WriteLine("2. Simple Calculator");
            Console.WriteLine("3. Employee Bonus Calculator");
            Console.WriteLine("4. Number Analysis");
            Console.WriteLine("5. Bank Account System");
            Console.WriteLine("6. Exit");

            Console.Write("Choose option: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid input. Enter a number.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    StudentGradeEvaluator.Run();
                    break;

                case 2:
                    SimpleCalculator.Run();
                    break;

                case 3:
                    EmployeeBonusCalculator.Run();
                    break;

                case 4:
                    NumberAnalysis.Run();
                    break;

                case 5:
                    BankAccountApp.Run();
                    break;

                case 6:
                    Console.WriteLine("Exiting...");
                    return;

                default:
                    Console.WriteLine("Invalid choice. Try again.");
                    break;
            }
        }
    }
}