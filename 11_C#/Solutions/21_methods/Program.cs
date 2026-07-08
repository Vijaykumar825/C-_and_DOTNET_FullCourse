namespace _21_methods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //methods are a block of code that performs a specific task. They are used to organize code and make it reusable. Methods can take parameters and return values.
            for (int i = 0; i < 5; i++)
            {
                string name = "vijay";
                singHappyBirthday(name);
            }
        }
        static void singHappyBirthday( String name)
        {
            Console.WriteLine("Happy Birthday to you");
            Console.WriteLine("Happy Birthday to you");
            Console.WriteLine("Happy Birthday dear "+ name);
            Console.WriteLine("Happy Birthday to you");
        }
    }
}
