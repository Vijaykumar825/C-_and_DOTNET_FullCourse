using Assignment3;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment3
{
    public class Developer : Employee
    {
        public override double CalculateSalary()
        {
            return BaseSalary * 1.10;
        }
    }
}
