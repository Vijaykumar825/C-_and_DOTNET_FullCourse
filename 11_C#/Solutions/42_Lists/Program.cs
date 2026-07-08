
using System.Collections.Generic;
namespace _42_Lists
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //List = data Strructure that represents a list of objectsthat can be accessed by index.
            //       similar to array,but can dynamically increse/decrese in size
            //       using System.Collections.Generic;

            List<String> food = new List<String>();
            food.Add("Pizza");
            food.Add("Hamburger");
            food.Add("Hotdog");
            food.Add("Fries");
            //food.Remove("Fries");
            food.Insert(0, "Sushi");
            //Console.WriteLine(food.Count);
            //Console.WriteLine(food.IndexOf("Pizza"));
            //Console.WriteLine(food.LastIndexOf("Fries"));
            //Console.WriteLine(food.Contains("Pizza"));
            //food.Sort();
            //food.Clear();
            String[] foodArray = food.ToArray();


            foreach (String item in food)
            {
                Console.WriteLine(item);
            }
        }
    }
}
