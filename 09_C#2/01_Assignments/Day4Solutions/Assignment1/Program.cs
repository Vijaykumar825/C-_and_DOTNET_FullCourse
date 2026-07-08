
using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n MENU ");
            Console.WriteLine("1. Student Grade Evaluator");
            Console.WriteLine("2. Simple Calculator");
            Console.WriteLine("3. Employee Bonus Calculator");
            Console.WriteLine("4. Number Analysis");
            Console.WriteLine("5. Exit");

            Console.Write("Choose option: ");
            int choice = int.Parse(Console.ReadLine());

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
                    return;

                default:
                    Console.WriteLine("Invalid Choice");
                    break;
            }
        }
    }
}