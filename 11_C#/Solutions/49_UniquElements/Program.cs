using System;
using System.Collections.Generic;
using System.Linq;
namespace _49_UniquElements
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Eneter the values of the List");
            string num=Console.ReadLine();
            List<int> input = num.Split(' ').Select(int.Parse).ToList();
            List<int> output = input.Distinct().ToList();
            foreach(int i in output)
            {
                Console.Write(i+" ");

            }


        }
    }
}
