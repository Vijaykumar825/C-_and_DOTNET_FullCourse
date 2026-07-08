using System;

public class NumberAnalysis
{
    public static void Run()
    {
        Console.Write("Enter Number: ");
        int n = int.Parse(Console.ReadLine());

        int even = 0, odd = 0, sum = 0;

        for (int i = 1; i <= n; i++)
        {
            sum += i;

            if (i % 2 == 0)
                even++;
            else
                odd++;
        }

        Console.WriteLine($"Even Count: {even}");
        Console.WriteLine($"Odd Count: {odd}");
        Console.WriteLine($"Sum: {sum}");
    }
}