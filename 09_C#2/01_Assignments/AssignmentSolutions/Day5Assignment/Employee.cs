using System;
using System.Collections.Generic;
using System.Text;

namespace Day5Assignment
{
    public class Employee
    {
        public string Name { get; set; }
        public double Salary { get; set; }
        public int Experience { get; set; }

        public double GetBonus()
        {
            if (Experience < 2) return Salary * 0.05;
            else if (Experience <= 5) return Salary * 0.10;
            else return Salary * 0.15;
        }

        public void Display()
        {
            double bonus = GetBonus();
            Console.WriteLine($"Employee: {Name}");
            Console.WriteLine($"Bonus: {bonus}");
            Console.WriteLine($"Final Salary: {Salary + bonus}");
        }
    }
}
