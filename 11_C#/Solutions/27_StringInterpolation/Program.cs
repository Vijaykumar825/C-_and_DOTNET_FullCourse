namespace _27_StringInterpolation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //String interpolation is a feature in C# that allows you to embed expressions directly within string literals. It provides a more readable and convenient syntax for formatting strings compared to traditional concatenation or string.Format methods.
            // To use string interpolation, you can prefix a string literal with the '$' symbol and then include expressions within curly braces '{}' inside the string. The expressions will be evaluated and their results will be included in the final string.
            //{} are placeholders for the expressions that you want to include in the string. You can include any valid C# expression within the curly braces, such as variables, method calls, or even complex expressions.
            String firstName = "vijay";
            String lastName = "kumar";
            int age = 24;
            //Console.WriteLine(firstName + " " + lastName);
            //Console.WriteLine(age);

            Console.WriteLine($"Hello {firstName} {lastName}");
            Console.WriteLine($"You age is {age} years old");
        }
    }
}
