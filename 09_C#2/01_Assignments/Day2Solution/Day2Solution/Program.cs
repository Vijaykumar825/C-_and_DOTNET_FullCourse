using System;
using System.Linq;

static class NumericExtensions
{
    // 1. Add n numbers
    public static int AddAll(this int[] arr) => arr.Sum();

    // 2. Subtract
    public static int SubtractAll(this int[] arr)
    {
        int result = arr[0];
        for (int i = 1; i < arr.Length; i++)
            result -= arr[i];
        return result;
    }

    // 3. Multiply
    public static int MultiplyAll(this int[] arr)
    {
        int result = 1;
        foreach (int i in arr)
            result *= i;
        return result;
    }

    // 4. Divide (float)
    public static float DivideAll(this float[] arr)
    {
        float result = arr[0];
        for (int i = 1; i < arr.Length; i++)
            result /= arr[i];
        return result;
    }

    // 5. Max
    public static int FindMax(this int[] arr) => arr.Max();

    // 6. Min
    public static int FindMin(this int[] arr) => arr.Min();

    // 7. Even
    public static bool IsEven(this int n) => n % 2 == 0;

    // 8. Odd
    public static bool IsOdd(this int n) => n % 2 != 0;

    // 9. Prime
    public static bool IsPrime(this int n)
    {
        if (n < 2) return false;
        for (int i = 2; i * i <= n; i++)
            if (n % i == 0) return false;
        return true;
    }

    // 10. Even in range
    public static void EvenRange(this int start, int end)
    {
        for (int i = start; i <= end; i++)
            if (i.IsEven()) Console.Write(i + " ");
        Console.WriteLine();
    }

    // 11. Odd in range
    public static void OddRange(this int start, int end)
    {
        for (int i = start; i <= end; i++)
            if (i.IsOdd()) Console.Write(i + " ");
        Console.WriteLine();
    }

    // 12. Prime in range
    public static void PrimeRange(this int start, int end)
    {
        for (int i = start; i <= end; i++)
            if (i.IsPrime()) Console.Write(i + " ");
        Console.WriteLine();
    }

    // 13. Table of a number
    public static void Table(this int n)
    {
        for (int i = 1; i <= 10; i++)
            Console.WriteLine($"{n} x {i} = {n * i}");
    }

    // 14. Tables 1–10 for range
    public static void Tables1To10(this int start, int end)
    {
        for (int i = start; i <= end; i++)
        {
            Console.WriteLine($"\nTable of {i}");
            for (int j = 1; j <= 10; j++)
                Console.WriteLine($"{i} x {j} = {i * j}");
        }
    }

    // 15. Tables custom range
    public static void TablesRange(this int start, int end, int from, int to)
    {
        for (int i = start; i <= end; i++)
        {
            Console.WriteLine($"\nTable of {i}");
            for (int j = from; j <= to; j++)
                Console.WriteLine($"{i} x {j} = {i * j}");
        }
    }

    // 16. Reverse number
    public static int ReverseNumber(this int n)
    {
        int rev = 0;
        while (n > 0)
        {
            rev = rev * 10 + n % 10;
            n /= 10;
        }
        return rev;
    }
}

static class StringExtensions
{
    // 1. Character count
    public static int CharCount(this string s) => s.Length;

    // 2. Palindrome
    public static bool IsPalindrome(this string s)
    {
        string rev = new string(s.Reverse().ToArray());
        return s.Equals(rev, StringComparison.OrdinalIgnoreCase);
    }

    // 3. Reverse sentence
    public static string ReverseSentence(this string s)
        => new string(s.Reverse().ToArray());

    // 4. Vowels, consonants, digits, special chars
    public static void Analyze(this string s)
    {
        int v = 0, c = 0, d = 0, sp = 0;

        foreach (char ch in s)
        {
            if (char.IsLetter(ch))
            {
                if ("aeiouAEIOU".Contains(ch)) v++;
                else c++;
            }
            else if (char.IsDigit(ch)) d++;
            else if (!char.IsWhiteSpace(ch)) sp++;
        }

        Console.WriteLine($"Vowels: {v}, Consonants: {c}, Digits: {d}, Special: {sp}");
    }

    // 5. Upper case
    public static string ToUpperCase(this string s) => s.ToUpper();

    // 6. Proper case
    public static string ToProperCase(this string s)
    {
        return string.Join(" ", s.Split(' ')
            .Where(w => w.Length > 0)
            .Select(w => char.ToUpper(w[0]) + w.Substring(1).ToLower()));
    }

    // 7. Combine
    public static string CombineWith(this string s1, string s2)
        => s1 + " " + s2;

    // 8. Remove extra spaces
    public static string RemoveExtraSpaces(this string s)
        => string.Join(" ", s.Split(' ', StringSplitOptions.RemoveEmptyEntries));

    // 9. Word count
    public static int WordCount(this string s)
        => s.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;

    // 10. Search substring
    public static bool ContainsSub(this string s, string sub)
        => s.Contains(sub);

    // 11. Count substring occurrences
    public static int CountOccurrences(this string s, string sub)
    {
        int count = 0, index = 0;
        while ((index = s.IndexOf(sub, index)) != -1)
        {
            count++;
            index += sub.Length;
        }
        return count;
    }
}

class Program
{
    static void Main()
    {
        // Numeric Demo
        int[] nums = { 10, 20, 30 };

        Console.WriteLine("Add: " + nums.AddAll());
        Console.WriteLine("Subtract: " + nums.SubtractAll());
        Console.WriteLine("Multiply: " + nums.MultiplyAll());

        float[] fnums = { 100f, 2f, 5f };
        Console.WriteLine("Divide: " + fnums.DivideAll());

        Console.WriteLine("Max: " + nums.FindMax());
        Console.WriteLine("Min: " + nums.FindMin());

        Console.WriteLine("7 is Even? " + 7.IsEven());
        Console.WriteLine("7 is Prime? " + 7.IsPrime());

        Console.WriteLine("\nEven numbers (1–20):");
        1.EvenRange(20);

        Console.WriteLine("\nPrime numbers (1–50):");
        1.PrimeRange(50);

        Console.WriteLine("\nTable of 5:");
        5.Table();

        Console.WriteLine("\nReverse of 1234: " + 1234.ReverseNumber());

        // String Demo
        string s = "hello world 123 !!";

        Console.WriteLine("\nChar Count: " + s.CharCount());
        Console.WriteLine("Palindrome: " + s.IsPalindrome());
        Console.WriteLine("Reverse: " + s.ReverseSentence());

        s.Analyze();

        Console.WriteLine("Upper: " + s.ToUpperCase());
        Console.WriteLine("Proper: " + s.ToProperCase());
        Console.WriteLine("Combine: " + s.CombineWith("CSharp"));

        Console.WriteLine("Remove spaces: " + "  hi   there   ".RemoveExtraSpaces());
        Console.WriteLine("Word count: " + s.WordCount());

        Console.WriteLine("Contains 'world'? " + s.ContainsSub("world"));
        Console.WriteLine("Occurrences of 'l': " + s.CountOccurrences("l"));
    }
}