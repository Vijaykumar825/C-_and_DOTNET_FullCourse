using System;

class Employee
{
    public string Name { get; set; }
    public double BaseSalary { get; set; }

    public virtual double CalculateSalary()
    {
        return BaseSalary;
    }
}

class Manager : Employee
{
    public override double CalculateSalary()
    {
        return BaseSalary + (BaseSalary * 0.20);
    }
}

class Developer : Employee
{
    public override double CalculateSalary()
    {
        return BaseSalary + (BaseSalary * 0.10);
    }
}

class EmployeeDemo
{
    public static void Run()
    {
        Console.Write("Enter Base Salary: ");
        double salary = double.Parse(Console.ReadLine());

        Employee m = new Manager();
        m.BaseSalary = salary;

        Employee d = new Developer();
        d.BaseSalary = salary;

        Console.WriteLine("Manager Salary = " + m.CalculateSalary());
        Console.WriteLine("Developer Salary = " + d.CalculateSalary());
    }
}