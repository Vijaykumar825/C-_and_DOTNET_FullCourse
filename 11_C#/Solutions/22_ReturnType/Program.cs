namespace _22_ReturnType
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //return = return data back to the place where a method is invoked
            double x;
            double y;
            double res;
            Console.WriteLine("Enetr the value of num1");
            x=Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enetr the value of num2");
            y=Convert.ToDouble(Console.ReadLine());
            res=multiply(x, y);
            Console.WriteLine(res);
        }
        static double multiply(double num1, double num2)
        {
            double result = num1 * num2;
            return result;
        }
    }
}
