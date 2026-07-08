using Assignment2;
using Assignment2;

class Program
{
    static void Main(string[] args)
    {
        BankAccount account = new BankAccount();

        while (true)
        {
            Console.WriteLine("\n1. Deposit");
            Console.WriteLine("2. Withdraw");
            Console.WriteLine("3. Check Balance");
            Console.WriteLine("4. Exit");
            Console.Write("Choose: ");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Enter amount: ");
                    double deposit = double.Parse(Console.ReadLine());
                    account.Deposit(deposit);
                    break;

                case 2:
                    Console.Write("Enter amount: ");
                    double withdraw = double.Parse(Console.ReadLine());
                    account.Withdraw(withdraw);
                    break;

                case 3:
                    Console.WriteLine($"Current Balance = {account.GetBalance()}");
                    break;

                case 4:
                    return;

                default:
                    Console.WriteLine("Invalid choice");
                    break;
            }
        }
    }
}