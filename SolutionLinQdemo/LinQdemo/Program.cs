namespace LINQDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
            // LINQ is a uniform Query language
            // used to work with any class 
            // that implements either IEnumerable / IQueryable interface
            // Arrays & collections implements IEnumearble
            // Databases implements IQueryable interface

            //LINQ can be used in 2 ways
            // 1. Query Syntax
            // 2. Method Syntax

            // Method Syntax
            // var varaible= (from rangevariable in array/collection
            //                select rangevariable);
            //                

            // iterate thru nums array

            // Deferred loading
            var list = (from x in nums
                        select x);
            // to iterate tru list
            foreach (var x in list)
            {
                Console.WriteLine(x);
            }

            // give me sum of all 
            int sum = (from x in nums
                       select x).Sum();
            Console.WriteLine("Sum is " + sum);

            float avg = (float)(from x in nums
                                select x).Average();
            Console.WriteLine("Avg is " + avg);

            // give max num

            int max = (from x in nums
                       select x).Max();
            Console.WriteLine("Max  number is " + max);

            // qurey runs in 2 ways
            // 1. Lazy loading/ deffered loading
            // 2. Eager laoding 

            List<int> listnums = new List<int> { 1, 2, 3, 4 };
            sum = (from x in listnums
                   select x).Sum();

            // give me even numbers
            var evenlist = (from x in listnums
                            where x % 2 == 0
                            select x).ToList();
            Console.WriteLine("even numbers are ");
            foreach (var x in evenlist)
                Console.WriteLine(x);

            List<string> names = new List<string>()
            { "ajay kumar sood",
             "deepak kumar",
            "lalita devi"};

            var namelist = (from x in names
                            where x.Contains("kumar")
                            select x).ToList();

            foreach (var tempname in namelist)
                Console.WriteLine(tempname);


            // search for name

            string name = (from x in names
                           where x.Contains("lalita devi sood")
                           select x).FirstOrDefault();

            Console.WriteLine("Name is " + name);

            // Method Syntax
            // here we use lambda functions

            //int[] nums = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
            list = nums.Select(x => x).ToList();
            foreach (var temp in list)
                Console.WriteLine(temp);

            max = nums.ToList().Max();

            // Sum 
            sum = nums.ToList().Sum();
            evenlist = nums.Where(x => x % 2 == 0).ToList();

            name = names.Where(x => x.Contains("lalit devi")).FirstOrDefault();

            // Query syntax is faster
































        }
    }
}
