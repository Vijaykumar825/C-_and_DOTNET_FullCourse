namespace _20_ArraysInC_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //array= a variable that stores multiple values.fixed size
            String[] cars = { "Volvo", "BMW", "Ford", "Mazda" };
            Console.WriteLine(cars[0]);
            /*for (int i=0; i < cars.Length; i++)
            {
                Console.WriteLine(cars[i]);
            }*/
            foreach (string i in cars)
            {
                Console.WriteLine(i);


            }
        }
    }
}
