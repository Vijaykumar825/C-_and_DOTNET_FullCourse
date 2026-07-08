using System;

class Program
{
    static void Main()
    {
        Calculator calc = new Calculator();

        Console.Write("Enter two numbers: ");
        string[] input = Console.ReadLine().Split();

        int a = int.Parse(input[0]);
        int b = int.Parse(input[1]);

        int sum = calc.Add(a, b);
        int diff = calc.Subtract(a, b);

        Console.WriteLine("Addition = " + sum);
        Console.WriteLine("Subtraction = " + diff);
    }
}