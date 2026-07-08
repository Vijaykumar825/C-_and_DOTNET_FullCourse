using Day16AssignmentLinq;
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<Employee> employees = new List<Employee>();

        while (true)
        {
            Console.WriteLine("\n1. Add Contract Employee");
            Console.WriteLine("2. Add Payroll Employee");
            Console.WriteLine("3. Display All");
            Console.WriteLine("4. Exit");
            Console.Write("Choice: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid choice");
                continue;
            }

            if (choice == 4)
                break;

            switch (choice)
            {
                case 1:
                    ContractEmployee ce = new ContractEmployee();

                    Console.Write("Enter ID: ");
                    ce.Id = Console.ReadLine();

                    Console.Write("Enter Name: ");
                    ce.Name = Console.ReadLine();

                    Console.Write("Enter Manager: ");
                    ce.ReportingManager = Console.ReadLine();

                    Console.Write("Enter Contract Date (yyyy-mm-dd): ");
                    ce.ContractDate = DateTime.Parse(Console.ReadLine());

                    Console.Write("Enter Duration (months): ");
                    ce.DurationMonths = int.Parse(Console.ReadLine());

                    Console.Write("Enter Charges: ");
                    ce.Charges = double.Parse(Console.ReadLine());

                    employees.Add(ce);
                    break;

                case 2:
                    PayrollEmployee pe = new PayrollEmployee();

                    Console.Write("Enter ID: ");
                    pe.Id = Console.ReadLine();

                    Console.Write("Enter Name: ");
                    pe.Name = Console.ReadLine();

                    Console.Write("Enter Manager: ");
                    pe.ReportingManager = Console.ReadLine();

                    Console.Write("Enter Joining Date (yyyy-mm-dd): ");
                    pe.JoiningDate = DateTime.Parse(Console.ReadLine());

                    Console.Write("Enter Experience: ");
                    pe.Experience = int.Parse(Console.ReadLine());

                    Console.Write("Enter Basic Salary: ");
                    pe.BasicSalary = double.Parse(Console.ReadLine());

                    employees.Add(pe);
                    break;

                case 3:
                    if (employees.Count == 0)
                    {
                        Console.WriteLine("No employees found.");
                    }
                    else
                    {
                        foreach (var emp in employees)
                        {
                            emp.Display();
                        }

                        Console.WriteLine($"\nTotal Employees: {employees.Count}");
                    }
                    break;

                default:
                    Console.WriteLine("Invalid option");
                    break;
            }
        }
    }
}