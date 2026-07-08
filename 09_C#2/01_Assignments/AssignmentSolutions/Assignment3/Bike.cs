using Assignment3;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment3
{
    public class Bike : Vehicle
    {
        public override double CalculateRental(int days)
        {
            double total = RentalRatePerDay * days;
            return total * 0.95;
        }
    }
}