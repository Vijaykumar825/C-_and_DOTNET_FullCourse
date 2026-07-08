namespace Day_4
{
    public class NumericFunctions
    {
        public int Add(params int[] nums)
        {
            int sum = 0;
            foreach (int n in nums)
                sum += n;

            return sum;
        }

        public bool IsPrime(int num)
        {
            if (num <= 1)
                return false;

            for (int i = 2; i <= num / 2; i++)
            {
                if (num % i == 0)
                    return false;
            }

            return true;
        }
    }
}