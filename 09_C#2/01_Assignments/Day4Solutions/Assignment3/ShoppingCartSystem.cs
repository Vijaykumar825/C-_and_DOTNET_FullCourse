using System;

public class Product
{
    private double price;

    public string Name { get; set; }

    public double Price
    {
        get { return price; }
        set
        {
            if (value >= 0)
                price = value;
        }
    }

    public virtual double CalculateDiscount()
    {
        return Price;
    }
}

public class Electronics : Product
{
    public override double CalculateDiscount()
    {
        return Price * 0.95;
    }
}

public class Clothing : Product
{
    public override double CalculateDiscount()
    {
        return Price * 0.85;
    }
}

public class ShoppingCartApp
{
    public static void Run()
    {
        Product e = new Electronics { Name = "Laptop", Price = 20000 };
        Product c = new Clothing { Name = "Shirt", Price = 2000 };

        Console.WriteLine("Electronics Final Price = " + e.CalculateDiscount());
        Console.WriteLine("Clothing Final Price = " + c.CalculateDiscount());
    }
}