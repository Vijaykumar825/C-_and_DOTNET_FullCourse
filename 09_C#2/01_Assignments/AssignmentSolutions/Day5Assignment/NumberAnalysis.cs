using System;
using System.Collections.Generic;
using System.Text;

namespace Day5Assignment
{
    public class NumberAnalysis
    {
        public int N { get; set; }

        public void Analyze()
        {
            int even = 0, odd = 0, sum = 0;

            for (int i = 1; i <= N; i++)
            {
                sum += i;
                if (i % 2 == 0) even++;
                else odd++;
            }

            Console.WriteLine($"Even Count: {even}");
            Console.WriteLine($"Odd Count: {odd}");
            Console.WriteLine($"Sum: {sum}");
        }
    }
}
