using System;
using System.Collections.Generic;

namespace EmployeeApp
{
    class Program
    {
        static void Main()
        {
            List<Employee> employees = new List<Employee>();

            while (true)
            {
                Console.WriteLine("1. Add Contract Employee");
                Console.WriteLine("2. Add Payroll Employee");
                Console.WriteLine("3. Display Employees");
                Console.WriteLine("4. Exit");

                int choice = int.Parse(Console.ReadLine());

                if (choice == 4)
                    break;

                if (choice == 1)
                {
                    Console.Write("ID: ");
                    int id = int.Parse(Console.ReadLine());

                    Console.Write("Name: ");
                    string name = Console.ReadLine();

                    Console.Write("Manager: ");
                    string manager = Console.ReadLine();

                    Console.Write("Contract Duration (months): ");
                    int duration = int.Parse(Console.ReadLine());

                    Console.Write("Charges: ");
                    double charges = double.Parse(Console.ReadLine());

                    ContractEmployee c =
                        new ContractEmployee(id, name, manager, DateTime.Now, duration, charges);

                    employees.Add(c);
                }
                else if (choice == 2)
                {
                    Console.Write("ID: ");
                    int id = int.Parse(Console.ReadLine());

                    Console.Write("Name: ");
                    string name = Console.ReadLine();

                    Console.Write("Manager: ");
                    string manager = Console.ReadLine();

                    Console.Write("Experience (years): ");
                    int exp = int.Parse(Console.ReadLine());

                    Console.Write("Basic Salary: ");
                    double basic = double.Parse(Console.ReadLine());

                    PayrollEmployee p =
                        new PayrollEmployee(id, name, manager, DateTime.Now, exp, basic);

                    employees.Add(p);
                }
                else if (choice == 3)
                {
                    foreach (var emp in employees)
                        emp.Display();

                    Console.WriteLine("Total Employees : " + employees.Count);
                }
            }
        }
    }
}