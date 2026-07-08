namespace _16_NestedLoops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //it is loops inside an another loop
            Console.Write("How many Rows : ");

            int rows = Convert.ToInt32(Console.ReadLine());
            Console.Write("how many Columns? : ");
            int Columns= Convert.ToInt32(Console.ReadLine());
            Console.Write("Which Symbol do you want to print the Triangle : ");
            String symbol=Console.ReadLine();
            for(int i=0;i<rows;i++)
            {
                for(int j = 0; j < Columns; j++)
                {
                    Console.Write(symbol);
                }
                Console.WriteLine();
            }
        }
    }
}
