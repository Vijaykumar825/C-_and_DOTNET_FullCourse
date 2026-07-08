using System;

class Assignment1
{
    static void Main()
    {
        int choice;

        do
        {
            Console.WriteLine("\n MENU");
            Console.WriteLine("1. Display Hello Message");
            Console.WriteLine("2. Arithmetic Operations (All)");
            Console.WriteLine("3. Arithmetic Based on Choice");
            Console.WriteLine("4. Display Name 10 Times");
            Console.WriteLine("5. Even Numbers (All Loops)");
            Console.WriteLine("6. Odd Numbers (All Loops)");
            Console.WriteLine("7. Table of a Number (All Loops)");
            Console.WriteLine("8. Numbers from 100 to 5 (gap 3)");
            Console.WriteLine("9. Display Variables in One Line");
            Console.WriteLine("10. Display Variables in Separate Lines");
            Console.WriteLine("0. Exit");

            Console.Write("Enter your choice: ");
            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.WriteLine("Hello! Welcome to C# Assignment.");
                    break;

                case 2:
                    Console.Write("Enter first number: ");
                    int a = int.Parse(Console.ReadLine());
                    Console.Write("Enter second number: ");
                    int b = int.Parse(Console.ReadLine());

                    Console.WriteLine("Addition: " + (a + b));
                    Console.WriteLine("Subtraction: " + (a - b));
                    Console.WriteLine("Product: " + (a * b));
                    Console.WriteLine("Quotient: " + (a / b));
                    break;

                case 3:
                    Console.Write("Enter first number: ");
                    int x = int.Parse(Console.ReadLine());
                    Console.Write("Enter second number: ");
                    int y = int.Parse(Console.ReadLine());

                    Console.WriteLine("1.Add  2.Subtract  3.Multiply  4.Divide");
                    int op = int.Parse(Console.ReadLine());

                    switch (op)
                    {
                        case 1:
                            Console.WriteLine("Result: " + (x + y));
                            break;
                        case 2:
                            Console.WriteLine("Result: " + (x - y));
                            break;
                        case 3:
                            Console.WriteLine("Result: " + (x * y));
                            break;
                        case 4:
                            Console.WriteLine("Result: " + (x / y));
                            break;
                        default:
                            Console.WriteLine("Invalid operation");
                            break;
                    }
                    break;

                case 4:
                    for (int i = 1; i <= 10; i++)
                    {
                        Console.WriteLine("Vijay");
                    }
                    break;

                case 5:
                    Console.WriteLine("Even Numbers (for loop):");
                    for (int i = 2; i <= 20; i += 2)
                        Console.Write(i + " ");

                    Console.WriteLine("\nEven Numbers (while loop):");
                    int j = 2;
                    while (j <= 20)
                    {
                        Console.Write(j + " ");
                        j += 2;
                    }

                    Console.WriteLine("\nEven Numbers (do-while loop):");
                    int k = 2;
                    do
                    {
                        Console.Write(k + " ");
                        k += 2;
                    } while (k <= 20);
                    break;

                case 6:
                    Console.WriteLine("Odd Numbers (for loop):");
                    for (int i = 1; i <= 20; i += 2)
                        Console.Write(i + " ");

                    Console.WriteLine("\nOdd Numbers (while loop):");
                    int m = 1;
                    while (m <= 20)
                    {
                        Console.Write(m + " ");
                        m += 2;
                    }

                    Console.WriteLine("\nOdd Numbers (do-while loop):");
                    int n = 1;
                    do
                    {
                        Console.Write(n + " ");
                        n += 2;
                    } while (n <= 20);
                    break;

                case 7:
                    Console.Write("Enter number: ");
                    int num = int.Parse(Console.ReadLine());

                    Console.WriteLine("Using for loop:");
                    for (int i = 1; i <= 10; i++)
                        Console.WriteLine(num + " x " + i + " = " + (num * i));

                    Console.WriteLine("Using while loop:");
                    int p = 1;
                    while (p <= 10)
                    {
                        Console.WriteLine(num + " x " + p + " = " + (num * p));
                        p++;
                    }

                    Console.WriteLine("Using do-while loop:");
                    int q = 1;
                    do
                    {
                        Console.WriteLine(num + " x " + q + " = " + (num * q));
                        q++;
                    } while (q <= 10);
                    break;

                case 8:
                    for (int i = 100; i >= 5; i -= 3)
                        Console.Write(i + " ");
                    break;

                case 9:
                    int a1 = 10, b1 = 20, c1 = 30;
                    Console.WriteLine(a1 + " " + b1 + " " + c1);
                    break;

                case 10:
                    int x1 = 5, y1 = 15, z1 = 25;
                    Console.WriteLine(x1);
                    Console.WriteLine(y1);
                    Console.WriteLine(z1);
                    break;

                case 0:
                    Console.WriteLine("Exiting...");
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }

        } while (choice != 0);
    }
}