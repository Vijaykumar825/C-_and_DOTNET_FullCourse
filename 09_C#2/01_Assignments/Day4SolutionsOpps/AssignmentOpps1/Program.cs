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
            Console.WriteLine("3. Display All Employees");
            Console.WriteLine("4. Exit");

            int choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                ContractEmployee c = new ContractEmployee();

                Console.Write("Enter ID: ");
                c.Id = int.Parse(Console.ReadLine());

                Console.Write("Enter Name: ");
                c.Name = Console.ReadLine();

                Console.Write("Enter Manager: ");
                c.Manager = Console.ReadLine();

                Console.Write("Enter Contract Date (yyyy-mm-dd): ");
                c.ContractDate = DateTime.Parse(Console.ReadLine());

                Console.Write("Enter Duration (months): ");
                c.Duration = int.Parse(Console.ReadLine());

                Console.Write("Enter Charges: ");
                c.Charges = double.Parse(Console.ReadLine());

                employees.Add(c);
            }
            else if (choice == 2)
            {
                PayrollEmployee p = new PayrollEmployee();

                Console.Write("Enter ID: ");
                p.Id = int.Parse(Console.ReadLine());

                Console.Write("Enter Name: ");
                p.Name = Console.ReadLine();

                Console.Write("Enter Manager: ");
                p.Manager = Console.ReadLine();

                Console.Write("Enter Joining Date (yyyy-mm-dd): ");
                p.JoiningDate = DateTime.Parse(Console.ReadLine());

                Console.Write("Enter Experience (years): ");
                p.Experience = int.Parse(Console.ReadLine());

                Console.Write("Enter Basic Salary: ");
                p.BasicSalary = double.Parse(Console.ReadLine());

                employees.Add(p);
            }
            else if (choice == 3)
            {
                foreach (var emp in employees)
                {
                    emp.Display(); // polymorphism
                }

                Console.WriteLine("\nTotal Employees: " + employees.Count);
            }
            else if (choice == 4)
            {
                break;
            }
        }
    }
}