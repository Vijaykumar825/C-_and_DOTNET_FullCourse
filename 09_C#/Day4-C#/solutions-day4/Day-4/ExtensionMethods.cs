namespace Day_4
{
    internal class ExtensionMethods
    {
        public void Run()
        {
            NumericFunctions numeric = new NumericFunctions();

            Console.WriteLine(numeric.Add(1, 2, 3));
            Console.WriteLine(numeric.IsPrime(2));

            string name = "abc";

            Console.WriteLine(name.ToLower());
            Console.WriteLine(name.ToUpper());
            Console.WriteLine(name.Length);

            Console.WriteLine(name.IsPalindrome());
        }
    }

    static class ExtensionToStringClass
    {
        public static bool IsPalindrome(this string str)
        {
            string rev = "";

            for (int i = str.Length - 1; i >= 0; i--)
                rev += str[i];

            return str == rev;
        }
    }
}