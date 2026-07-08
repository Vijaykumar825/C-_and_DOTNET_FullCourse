using System;

class Product
{
    private int pcode;

    public string PName { get; set; }
    public int QtyInStock { get; set; }
    public bool DiscountAllowed { get; set; }
    public double Price { get; set; }

    public static string Brand = "MyBrand";

    public int PCode
    {
        get { return pcode; }
    }

    public Product(int code, string name, int qty, bool discount, double price)
    {
        pcode = code;
        PName = name;
        QtyInStock = qty;
        DiscountAllowed = discount;
        Price = price;
    }

    public void Display()
    {
        Console.WriteLine($"Code: {pcode}, Name: {PName}, Qty: {QtyInStock}, Price: {Price}, Discount: {DiscountAllowed}, Brand: {Brand}");
    }
}