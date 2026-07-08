using System;

class Product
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
            else
                Console.WriteLine("Invalid Price");
        }
    }

    public virtual double CalculateDiscount()
    {
        return Price;
    }
}

class Electronics : Product
{
    public override double CalculateDiscount()
    {
        return Price - (Price * 0.05);
    }
}

class Clothing : Product
{
    public override double CalculateDiscount()
    {
        return Price - (Price * 0.15);
    }
}

class ProductDemo
{
    public static void Run()
    {
        Electronics e = new Electronics();

        Console.Write("Enter Electronics Price: ");
        e.Price = double.Parse(Console.ReadLine());

        Console.WriteLine("Final Price after 5% discount = " + e.CalculateDiscount());
    }
}