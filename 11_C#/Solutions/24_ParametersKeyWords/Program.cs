namespace _24_ParametersKeyWords
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //params keyword = a method parameter that takes a variable number of arguments.
            //                 The parameter type must be a single - dimentional array

            double total = Checkout(3.99, 5.75, 15);
            Console.WriteLine(total);

        }
        static double Checkout(params double[] prices)
        {
            double total = 0;
            foreach (double price in prices)
            {
                total += price;
            }
            return total;
        }
    }
}
