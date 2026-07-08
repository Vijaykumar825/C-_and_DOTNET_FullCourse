using System;

namespace EmployeeApp
{
    public class Employee
    {
        public int EmpId { get; set; }
        public string Name { get; set; }
        public string Manager { get; set; }

        public Employee() { }

        public Employee(int id, string name, string manager)
        {
            EmpId = id;
            Name = name;
            Manager = manager;
        }

        public virtual void Display()
        {
            Console.WriteLine("Employee ID : " + EmpId);
            Console.WriteLine("Name        : " + Name);
            Console.WriteLine("Manager     : " + Manager);
        }
    }
}