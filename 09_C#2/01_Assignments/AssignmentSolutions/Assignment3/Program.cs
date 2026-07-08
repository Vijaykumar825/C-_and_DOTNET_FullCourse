using Assignment3;
using Assignment3;

class Program
{
    static void Main()
    {
        // 🔹 Bank
        BankAccount acc = new BankAccount();
        acc.AccountNumber = 101;
        acc.Deposit(5000);
        acc.Withdraw(2000);

        // 🔹 Employee (POLYMORPHISM)
        Employee emp;

        emp = new Manager { Name = "Boss", BaseSalary = 50000 };
        Console.WriteLine($"Manager Salary: {emp.CalculateSalary()}");

        emp = new Developer { Name = "Dev", BaseSalary = 50000 };
        Console.WriteLine($"Developer Salary: {emp.CalculateSalary()}");

        // 🔹 Product
        Product p;

        p = new Electronics { Name = "Laptop", Price = 20000 };
        Console.WriteLine($"Electronics Final Price: {p.CalculateDiscount()}");

        p = new Clothing { Name = "Shirt", Price = 2000 };
        Console.WriteLine($"Clothing Final Price: {p.CalculateDiscount()}");

        // 🔹 Vehicle
        Vehicle v;

        v = new Car { Brand = "Honda", RentalRatePerDay = 2000 };
        Console.WriteLine($"Car Rental: {v.CalculateRental(3)}");

        v = new Bike { Brand = "Yamaha", RentalRatePerDay = 500 };
        Console.WriteLine($"Bike Rental: {v.CalculateRental(3)}");
    }
}
