namespace _26_TernaryOperator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Conditional operator (ternary operator) is a shorthand for an if-else statement
            //(condition) ? expression1 : expression2;
            double temperature = 20;
            String message;

            message=(temperature>30) ? "It's hot outside" : "It's cold outside";
            Console.WriteLine(message);
        }
    }
}
