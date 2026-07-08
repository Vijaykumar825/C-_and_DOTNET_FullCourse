using System;

public class SimpleCalculator
{
    public static void Run()
    {
        Console.Write("Enter First Number: ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("Enter Second Number: ");
        double b = double.Parse(Console.ReadLine());

        Console.Write("Enter Operator (+ - * /): ");
        char op = Convert.ToChar(Console.ReadLine());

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
                    Console.WriteLine("Division by zero not allowed");
                else
                    Console.WriteLine("Result: " + (a / b));
                break;

            default:
                Console.WriteLine("Invalid Operator");
                break;
        }
    }
}