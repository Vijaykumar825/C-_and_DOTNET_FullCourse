namespace _13_LogicalOperators
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("What is the temp outside:(C)");
            double temp=Convert.ToDouble(Console.ReadLine());
            if (temp>=10 && temp<=25)
            {
                Console.WriteLine("It's Warm Outside!");

            }
            else if(temp <=-50 || temp <= 9)
            {
                Console.WriteLine("It's Cool Outside");
            }
        }
    }
}
