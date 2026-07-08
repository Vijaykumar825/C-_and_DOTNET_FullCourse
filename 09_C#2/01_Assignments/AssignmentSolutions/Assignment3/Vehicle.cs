using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment3
{
    public class Vehicle
    {
        public string Brand { get; set; }
        public double RentalRatePerDay { get; set; }

        public virtual double CalculateRental(int days)
        {
            return RentalRatePerDay * days;
        }
    }
}
