namespace _10_StringMethods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            String fullName = "Vijay Kumar";
            String phonenum = "6309-725-364";
            //fullName = fullName.ToUpper();
            //fullName = fullName.ToLower();
            Console.WriteLine(fullName);
            phonenum=phonenum.Replace("-", "/");
            Console.WriteLine(phonenum);

            String userName = fullName.Insert(0, "Mr.");
            Console.WriteLine(userName);

            Console.WriteLine(fullName.Length);
            String firstName=fullName.Substring(0, 3);
            String lastName = fullName.Substring(6, 3);
            Console.WriteLine(firstName);
            Console.WriteLine(lastName);


        }
    }
}
