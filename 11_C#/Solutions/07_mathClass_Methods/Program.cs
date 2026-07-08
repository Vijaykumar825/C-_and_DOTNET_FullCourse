namespace _07_mathClass_Methods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double x = 3;
            double y = 5;
            //double a=Math.Pow(x, 3); 
            //double a=-Math.Sqrt(x);
            //double b=Math.Abs(a);
            //double d=Math.Round(x);
            //double e=Math.Ceiling(x);
            //double f=Math.Floor(x);

            double z =Math.Max(x,y);
            double a = Math.Min(x,y);

            Console.WriteLine(z);
            Console.WriteLine(a);

            //Console.WriteLine(b);

        }
    }
}
