namespace _11_IfStatements
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please enter your  age ");
            int age=Convert.ToInt32(Console.ReadLine());
            if (age > 18)
            {
                Console.WriteLine("you are eligible");
            }
            else
            {
                Console.WriteLine("your are not eligible");
            }
        }
    }
}
