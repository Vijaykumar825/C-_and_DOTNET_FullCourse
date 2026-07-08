using Day16AssignmentLinq;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Day16AssignmentLinq
{
    public class ContractEmployee : Employee
    {
        public DateTime ContractDate { get; set; }
        public int DurationMonths { get; set; }
        public double Charges { get; set; }

        public override void Display()
        {
            Console.WriteLine("\n--- Contract Employee ---");
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Manager: {ReportingManager}");
            Console.WriteLine($"Contract Date: {ContractDate.ToShortDateString()}");
            Console.WriteLine($"Duration: {DurationMonths} months");
            Console.WriteLine($"Charges: {Charges}");
        }
    }
}
