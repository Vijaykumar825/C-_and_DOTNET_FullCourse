using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Choose Program");
        Console.WriteLine("1 - Student Grade");
        Console.WriteLine("2 - Calculator");
        Console.WriteLine("3 - Employee Bonus");
        Console.WriteLine("4 - Number Analysis");

        int choice = int.Parse(Console.ReadLine());

        switch (choice)
        {
            case 1:
                Program1.GradeProgram();
                break;

            case 2:
                Program2.CalculatorProgram();
                break;

            case 3:
                Program3.BonusProgram();
                break;

            case 4:
                Program4.NumberAnalysis();
                break;

            default:
                Console.WriteLine("Invalid Choice");
                break;
        }
    }
}