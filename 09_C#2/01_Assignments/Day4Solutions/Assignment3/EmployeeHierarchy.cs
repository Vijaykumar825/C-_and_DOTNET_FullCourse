using System;

public class Employee
{
    public string Name { get; set; }
    public double BaseSalary { get; set; }

    public virtual double CalculateSalary()
    {
        return BaseSalary;
    }
}

public class Manager : Employee
{
    public override double CalculateSalary()
    {
        return BaseSalary * 1.20;
    }
}

public class Developer : Employee
{
    public override double CalculateSalary()
    {
        return BaseSalary * 1.10;
    }
}

public class EmployeeApp
{
    public static void Run()
    {
        Console.Write("Enter Base Salary: ");
        double salary = double.Parse(Console.ReadLine());

        Employee m = new Manager { BaseSalary = salary };
        Employee d = new Developer { BaseSalary = salary };

        Console.WriteLine("Manager Salary = " + m.CalculateSalary());
        Console.WriteLine("Developer Salary = " + d.CalculateSalary());
    }
}