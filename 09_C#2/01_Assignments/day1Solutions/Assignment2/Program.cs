using System;

class Assignment2
{
    static void Main()
    {
        // 1. Sum and Average of Array
        Console.WriteLine(" 1. Sum & Average");
        int[] arr = { 10, 20, 30, 40, 50 };
        int sum = 0;

        foreach (int i in arr)
            sum += i;

        double avg = (double)sum / arr.Length;

        Console.WriteLine("Sum = " + sum);
        Console.WriteLine("Average = " + avg);


        // 2. Sum of 3x3 Matrices
        Console.WriteLine("\n 2. Sum of 3x3 Matrices ");

        int[,] A = {
            {1,2,3},
            {4,5,6},
            {7,8,9}
        };

        int[,] B = {
            {9,8,7},
            {6,5,4},
            {3,2,1}
        };

        int[,] C = new int[3, 3];

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                C[i, j] = A[i, j] + B[i, j];
                Console.Write(C[i, j] + " ");
            }
            Console.WriteLine();
        }


        // 3. Maximum Element in Array
        Console.WriteLine("\n 3. Maximum Element");

        int[] arr2 = { 5, 12, 7, 25, 3 };
        int max = arr2[0];

        foreach (int i in arr2)
        {
            if (i > max)
                max = i;
        }

        Console.WriteLine("Maximum = " + max);


        // 4. Column-wise Sum (2D Array)
        Console.WriteLine("\n 4. Column-wise Sum ");

        int[,] matrix = {
            {1,2,3},
            {4,5,6},
            {7,8,9}
        };

        for (int j = 0; j < 3; j++)
        {
            int colSum = 0;
            for (int i = 0; i < 3; i++)
            {
                colSum += matrix[i, j];
            }
            Console.WriteLine("Column " + j + " Sum = " + colSum);
        }


        // 5. Row-wise Sum (2D Array)
        Console.WriteLine("\n 5. Row-wise Sum ");

        for (int i = 0; i < 3; i++)
        {
            int rowSum = 0;
            for (int j = 0; j < 3; j++)
            {
                rowSum += matrix[i, j];
            }
            Console.WriteLine("Row " + i + " Sum = " + rowSum);
        }
    }
}