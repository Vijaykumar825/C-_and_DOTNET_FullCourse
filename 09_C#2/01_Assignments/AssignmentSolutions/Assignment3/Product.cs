using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment3
{
    public class Product
    {
        private double price;

        public string Name { get; set; }

        public double Price
        {
            get { return price; }
            set
            {
                if (value > 0)
                    price = value;
            }
        }

        public virtual double CalculateDiscount()
        {
            return Price;
        }
    }
}
