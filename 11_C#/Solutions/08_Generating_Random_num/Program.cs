namespace _08_Generating_Random_num
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random=new Random();
            //int num=random.Next(1,21);
            double num = random.Next(1,21);
            Console.WriteLine(num);
        }
    }
}
