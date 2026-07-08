namespace _52_ReverseString
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enetr the String");
            string input = Console.ReadLine()??" ";
            string rev = "";
            for(int i = input.Length-1; i >= 0; i--)
            {
                rev += input[i];
            }
            Console.Write(rev);
        }
    }
}
