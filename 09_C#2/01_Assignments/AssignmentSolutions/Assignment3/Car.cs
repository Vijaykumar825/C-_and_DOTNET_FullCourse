using Assignment3;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment3
{
    public class Car : Vehicle
    {
        public override double CalculateRental(int days)
        {
            return (RentalRatePerDay * days) + 500;
        }
    }
}
