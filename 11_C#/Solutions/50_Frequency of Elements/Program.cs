using System;
using System.Collections.Generic;
using System.Linq;

namespace _50_Frequency_of_Elements
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Eneter the List : ");
            string num = Console.ReadLine() ?? " ";
            List<int>input = num.Split(' ',StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
            Dictionary<int, int> output = new Dictionary<int,int>();
            foreach(int i in input)
            {
                if (output.ContainsKey(i))
                {
                    output[i]++;
                }
                else
                {
                    output[i] = 1;
                }
            }
            foreach(var item in output)
            {
                Console.WriteLine(item.Key + ":" + item.Value);
            }
        }
    }
}
