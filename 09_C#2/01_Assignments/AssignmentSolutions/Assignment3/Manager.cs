using Assignment3;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment3
{
    public class Manager : Employee
    {
        public override double CalculateSalary()
        {
            return BaseSalary * 1.20;
        }
    }
}