using System;

class Program2
{
    public static void CalculatorProgram()
    {
        Console.Write("Enter First Number: ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("Enter Second Number: ");
        double b = double.Parse(Console.ReadLine());

        Console.Write("Enter Operator (+ - * /): ");
        char op = char.Parse(Console.ReadLine());

        switch (op)
        {
            case '+':
                Console.WriteLine("Result: " + (a + b));
                break;

            case '-':
                Console.WriteLine("Result: " + (a - b));
                break;

            case '*':
                Console.WriteLine("Result: " + (a * b));
                break;

            case '/':
                if (b == 0)
                    Console.WriteLine("Cannot divide by zero");
                else
                    Console.WriteLine("Result: " + (a / b));
                break;

            default:
                Console.WriteLine("Invalid Operator");
                break;
        }
    }
}