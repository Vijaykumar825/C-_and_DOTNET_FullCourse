using dllassignment;
using System;

namespace dllassignment
{
    class Program
    {
        static void Main()
        {
            NumericFunctions num = new NumericFunctions();
            StringFunctions str = new StringFunctions();

            Console.WriteLine("Add: " + num.Add(1, 2, 3, 4));
            Console.WriteLine("Subtract: " + num.Subtract(10, 5));
            Console.WriteLine("Multiply: " + num.Multiply(5, 4));
            Console.WriteLine("Divide: " + num.Divide(10, 2));

            Console.WriteLine("Max: " + num.Max(10, 20));
            Console.WriteLine("Min: " + num.Min(10, 20));

            Console.WriteLine("IsEven: " + num.IsEven(10));
            Console.WriteLine("IsOdd: " + num.IsOdd(11));
            Console.WriteLine("IsPrime: " + num.IsPrime(7));

            Console.WriteLine("\nEven numbers 1-20");
            num.DisplayEvenRange(1, 20);

            Console.WriteLine("\nPrime numbers 1-50");
            num.DisplayPrimeRange(1, 50);

            Console.WriteLine("\nTable of 5");
            num.DisplayTable(5);

            Console.WriteLine("\nReverse number: " + num.ReverseNumber(12345));

            string sentence = "hello world 123";

            Console.WriteLine("\nCharacters: " + str.CountCharacters(sentence));
            Console.WriteLine("Palindrome: " + str.IsPalindrome("madam"));
            Console.WriteLine("Reverse: " + str.ReverseSentence(sentence));

            str.CountCharactersType(sentence);

            Console.WriteLine("Uppercase: " + str.ToUpperCase(sentence));
            Console.WriteLine("Proper case: " + str.ProperCase(sentence));

            Console.WriteLine("Combine: " + str.Combine("Hello", "World"));

            Console.WriteLine("Remove spaces: " + str.RemoveExtraSpaces("hello   world   csharp"));

            Console.WriteLine("Word count: " + str.CountWords(sentence));

            Console.WriteLine("Search substring: " + str.SearchSubstring(sentence, "world"));

            Console.WriteLine("Occurrences: " + str.CountOccurrences("abc abc abc", "abc"));
        }
    }
}