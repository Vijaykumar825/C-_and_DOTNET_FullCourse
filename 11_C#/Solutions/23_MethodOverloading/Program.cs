namespace _23_MethodOverloading
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //method oeverloading  = methods share name, but different parameters
            //method signature = method name + parameters (not return type)
            //                   methods must have a signature
            double total = 0;
            total = add(1.2, 2.4);
            double total2 = 0;
            total2 = add(1, 3, 4);
            Console.WriteLine(total);
            Console.WriteLine(total2);




        }




        static  double add(double a, double b)
        {
            return a + b;
        }
        static double add(double a, double b, double c)
        {
            return a + b + c;

        }
    }
}
