using Day16AssignmentLinq;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Day16AssignmentLinq
{
    public class PayrollEmployee : Employee
    {
        public DateTime JoiningDate { get; set; }
        public int Experience { get; set; }
        public double BasicSalary { get; set; }

        private double DA;
        private double HRA;
        private double PF;

        public double CalculateNetSalary()
        {
            if (Experience > 10)
            {
                DA = 0.10 * BasicSalary;
                HRA = 0.085 * BasicSalary;
                PF = 6200;
            }
            else if (Experience > 7)
            {
                DA = 0.07 * BasicSalary;
                HRA = 0.065 * BasicSalary;
                PF = 4100;
            }
            else if (Experience > 5)
            {
                DA = 0.041 * BasicSalary;
                HRA = 0.038 * BasicSalary;
                PF = 1800;
            }
            else
            {
                DA = 0.019 * BasicSalary;
                HRA = 0.02 * BasicSalary;
                PF = 1200;
            }

            return BasicSalary + DA + HRA - PF;
        }

        public override void Display()
        {
            double net = CalculateNetSalary();

            Console.WriteLine("\n--- Payroll Employee ---");
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Manager: {ReportingManager}");
            Console.WriteLine($"Joining Date: {JoiningDate.ToShortDateString()}");
            Console.WriteLine($"Experience: {Experience} years");
            Console.WriteLine($"Basic Salary: {BasicSalary}");
            Console.WriteLine($"DA: {DA}");
            Console.WriteLine($"HRA: {HRA}");
            Console.WriteLine($"PF: {PF}");
            Console.WriteLine($"Net Salary: {net}");
        }
    }
}