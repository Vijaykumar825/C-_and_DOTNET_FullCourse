using Assignment3;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment3
{
    public class Clothing : Product
    {
        public override double CalculateDiscount()
        {
            return Price * 0.85;
        }
    }
}
