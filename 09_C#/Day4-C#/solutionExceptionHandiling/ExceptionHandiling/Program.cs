using System;

namespace ExceptionHandling
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num = 0;

            try
            {
                Console.Write("Enter a number: ");
                num = int.Parse(Console.ReadLine());

                Console.WriteLine("The number is " + num);
            }
            catch (Exception e)
            {
                Console.WriteLine("Error occurred: " + e.Message);
            }
        }
    }
}