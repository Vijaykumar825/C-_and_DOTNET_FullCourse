using System;

namespace dllassignment
{
    public class NumericFunctions
    {
        public int Add(params int[] nums)
        {
            int sum = 0;
            foreach (int n in nums)
                sum += n;
            return sum;
        }

        public int Subtract(int a, int b)
        {
            return a - b;
        }

        public int Multiply(int a, int b)
        {
            return a * b;
        }

        public float Divide(int a, int b)
        {
            return (float)a / b;
        }

        public int Max(int a, int b)
        {
            return a > b ? a : b;
        }

        public int Min(int a, int b)
        {
            return a < b ? a : b;
        }

        public bool IsEven(int num)
        {
            return num % 2 == 0;
        }

        public bool IsOdd(int num)
        {
            return num % 2 != 0;
        }

        public bool IsPrime(int num)
        {
            if (num <= 1)
                return false;

            for (int i = 2; i <= num / 2; i++)
            {
                if (num % i == 0)
                    return false;
            }

            return true;
        }

        public void DisplayEvenRange(int start, int end)
        {
            for (int i = start; i <= end; i++)
                if (IsEven(i))
                    Console.WriteLine(i);
        }

        public void DisplayOddRange(int start, int end)
        {
            for (int i = start; i <= end; i++)
                if (IsOdd(i))
                    Console.WriteLine(i);
        }

        public void DisplayPrimeRange(int start, int end)
        {
            for (int i = start; i <= end; i++)
                if (IsPrime(i))
                    Console.WriteLine(i);
        }

        public void DisplayTable(int num)
        {
            for (int i = 1; i <= 10; i++)
                Console.WriteLine(num + " x " + i + " = " + num * i);
        }

        public void DisplayTablesRange(int start, int end)
        {
            for (int i = start; i <= end; i++)
            {
                Console.WriteLine("Table of " + i);
                DisplayTable(i);
                Console.WriteLine();
            }
        }

        public int ReverseNumber(int num)
        {
            int rev = 0;

            while (num > 0)
            {
                int digit = num % 10;
                rev = rev * 10 + digit;
                num /= 10;
            }

            return rev;
        }
    }
}