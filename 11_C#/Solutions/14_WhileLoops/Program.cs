namespace _14_WhileLoops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Your name");
            String name = Console.ReadLine();
            while (name == "")
            {
                Console.WriteLine("Enter your Name");
                name = Console.ReadLine();

            }
            Console.WriteLine("Your name is "+name);
        }
    }
}
