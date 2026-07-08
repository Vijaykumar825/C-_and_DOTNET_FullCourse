namespace _51_PalindromeOrNot
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the String");
            string input = Console.ReadLine();
            bool isPalindrome = true;
            int left = 0;
            int right = input.Length-1;
            while (left < right)
            {
                if (input[left] != input[right])
                {
                    isPalindrome = false;
                    break;
                }
                left++;
                right--;
            }
            if (isPalindrome)
            {
                Console.WriteLine("it is a palindrome");

            }
            else
            {
                Console.WriteLine("not a Palindrom");
            }
        }
    }
}
