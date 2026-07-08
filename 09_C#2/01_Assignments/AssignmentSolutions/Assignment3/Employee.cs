using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment3
{
    public class Employee
    {
        public string Name { get; set; }
        public double BaseSalary { get; set; }

        public virtual double CalculateSalary()
        {
            return BaseSalary;
        }
    }
}
