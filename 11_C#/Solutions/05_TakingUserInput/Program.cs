namespace _05_TakingUserInput
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("What is your name");
            String name=Console.ReadLine();
            Console.WriteLine("What is your name");
            int age = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Hello "+ name);
            Console.WriteLine("Your Age is " + age +" Years old");

        }
    }
}
