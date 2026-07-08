namespace Variables
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x;//decleartion
            x = 123;//intialization
            int y = 234;

            int z = x + y;
            int age = 21;

            double height = 305.2;
            char symbol = 'A';  
            bool alive = false;



            Console.WriteLine(x);
            Console.WriteLine(y);
            Console.WriteLine("the additon of x & y is "+ z);
            Console.WriteLine("your age is " + age);
            Console.WriteLine(symbol);
            Console.WriteLine(height);
            Console.WriteLine("Are you alive -> "+ alive);
            Console.ReadLine();

        }
    }
}
