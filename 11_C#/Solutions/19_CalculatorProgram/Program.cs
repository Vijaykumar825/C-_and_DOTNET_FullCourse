namespace _19_CalculatorProgram
{
    internal class Program
    {
        static void Main(string[] args)
        {
            do
            {
                double num1 = 0, num2 = 0;
                double result = 0;
                Console.WriteLine("-------------------------------------------");
                Console.WriteLine("Welcome to the Calculator Program!");
                Console.WriteLine("-------------------------------------------");
                Console.Write("Enter the num 1 : ");
                num1 = Convert.ToDouble(Console.ReadLine());
                Console.Write("Enetr the num 2 : ");
                num2 = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("Select your option to perform Arthemetic Operations");
                Console.WriteLine("\t + -> Addition");
                Console.WriteLine("\t - -> Subtraction");
                Console.WriteLine("\t * -> Multiplication");
                Console.WriteLine("\t / -> Division");
                Console.Write("Enter the option you want : ");

                switch (Console.ReadLine())
                {
                    case "+":
                        result = num1 + num2;
                        Console.WriteLine("result : " + result);
                        break;
                    case "-":
                        Console.WriteLine("result : " + (num1 - num2));
                        break;
                    case "*":
                        Console.WriteLine("result : " + (num1 * num2));
                        break;
                    case "/":
                        Console.WriteLine("result : " + (num1 / num2));
                        break;
                    default:
                        Console.WriteLine("Invalid Option");
                        break;
                }
                Console.WriteLine("Do you want to continue? (Y/N)");

            } while (Console.ReadLine().ToUpper()=="Y");



        }
    }
}
