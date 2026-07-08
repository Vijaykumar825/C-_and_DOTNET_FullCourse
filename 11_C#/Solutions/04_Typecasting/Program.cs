namespace Typecasting
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //type casting = Converting a value to a different data type 
            //               Useful when we accept user input(string)
            //               Different data types can do different things
            double a = 3.14;
            
            int b=Convert.ToInt32(a);
            Console.WriteLine(a);
            Console.WriteLine(a.GetType());
            Console.WriteLine(b);
            Console.WriteLine(b.GetType());
            

            int c = 1233;
            String f=Convert.ToString(c);
            Console.WriteLine(c.GetType());
            Console.WriteLine(f);
            Console.WriteLine(f.GetType());

            String s = "$";
            char v=Convert.ToChar(s);
            Console.WriteLine(v);
            Console.WriteLine(v.GetType());

            string n = "true";
            bool j= Convert.ToBoolean(n);
            Console.WriteLine(n);
            Console.WriteLine(j.GetType());

            Console.ReadLine();

        }
    }
}
