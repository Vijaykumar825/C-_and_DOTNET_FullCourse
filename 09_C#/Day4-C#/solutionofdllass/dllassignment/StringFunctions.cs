using System;

namespace dllassignment
{
    public class StringFunctions
    {
        public int CountCharacters(string sentence)
        {
            return sentence.Length;
        }

        public bool IsPalindrome(string str)
        {
            string rev = ReverseSentence(str);
            return str.Equals(rev, StringComparison.OrdinalIgnoreCase);
        }

        public string ReverseSentence(string str)
        {
            char[] arr = str.ToCharArray();
            Array.Reverse(arr);
            return new string(arr);
        }

        public void CountCharactersType(string str)
        {
            int vowels = 0, consonants = 0, digits = 0, special = 0;

            foreach (char c in str)
            {
                if ("aeiouAEIOU".Contains(c))
                    vowels++;
                else if (char.IsLetter(c))
                    consonants++;
                else if (char.IsDigit(c))
                    digits++;
                else
                    special++;
            }

            Console.WriteLine("Vowels: " + vowels);
            Console.WriteLine("Consonants: " + consonants);
            Console.WriteLine("Digits: " + digits);
            Console.WriteLine("Special Characters: " + special);
        }

        public string ToUpperCase(string str)
        {
            return str.ToUpper();
        }

        public string ProperCase(string str)
        {
            string[] words = str.Split(' ');
            string result = "";

            foreach (string w in words)
            {
                if (w.Length > 0)
                    result += char.ToUpper(w[0]) + w.Substring(1).ToLower() + " ";
            }

            return result.Trim();
        }

        public string Combine(string s1, string s2)
        {
            return s1 + " " + s2;
        }

        public string RemoveExtraSpaces(string str)
        {
            return string.Join(" ", str.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        }

        public int CountWords(string str)
        {
            return str.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
        }

        public bool SearchSubstring(string str, string sub)
        {
            return str.Contains(sub);
        }

        public int CountOccurrences(string str, string sub)
        {
            int count = 0;
            int index = 0;

            while ((index = str.IndexOf(sub, index)) != -1)
            {
                count++;
                index += sub.Length;
            }

            return count;
        }
    }
}