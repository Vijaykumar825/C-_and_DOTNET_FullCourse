using System;
using System.Collections.Generic;
using System.Text;

namespace Day5Assignment
{
    public class Calculator
    {
        public double Calculate(double a, double b, char op)
        {
            switch (op)
            {
                case '+': return a + b;
                case '-': return a - b;
                case '*': return a * b;
                case '/':
                    if (b == 0)
                    {
                        Console.WriteLine("Division by zero error");
                        return 0;
                    }
                    return a / b;

                default:
                    Console.WriteLine("Invalid operator");
                    return 0;
            }
        }
    }
}
