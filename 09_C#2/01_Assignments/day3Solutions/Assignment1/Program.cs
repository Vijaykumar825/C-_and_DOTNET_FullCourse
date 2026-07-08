using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static List<Product> products = new List<Product>()
    {
        new Product(1, "Rice", 10, true, 50),
        new Product(2, "Soap", 20, true, 25),
        new Product(3, "Oil", 15, false, 120),
        new Product(4, "Shampoo", 8, true, 150),
        new Product(5, "Sugar", 12, false, 40)
    };

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\nWho are you?");
            Console.WriteLine("1. Admin");
            Console.WriteLine("2. Customer");
            Console.WriteLine("3. Exit");

            int role = int.Parse(Console.ReadLine());

            if (role == 1)
                AdminMenu();
            else if (role == 2)
                CustomerMenu();
            else if (role == 3)
                break;
            else
                Console.WriteLine("Invalid choice");
        }
    }

    // ---------------- ADMIN ----------------
    static void AdminMenu()
    {
        while (true)
        {
            Console.WriteLine("\nAdmin Menu");
            Console.WriteLine("1. Add Product");
            Console.WriteLine("2. Display Products");
            Console.WriteLine("3. Back");

            int choice = int.Parse(Console.ReadLine());

            if (choice == 1)
                AddProduct();
            else if (choice == 2)
                DisplayProducts();
            else if (choice == 3)
                break;
        }
    }

    static void AddProduct()
    {
        Console.Write("Enter Code: ");
        int code = int.Parse(Console.ReadLine());

        Console.Write("Enter Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Quantity: ");
        int qty = int.Parse(Console.ReadLine());

        Console.Write("Discount Allowed (true/false): ");
        bool discount = bool.Parse(Console.ReadLine());

        Console.Write("Enter Price: ");
        double price = double.Parse(Console.ReadLine());

        products.Add(new Product(code, name, qty, discount, price));

        Console.WriteLine("Product Added!");
    }

    static void DisplayProducts()
    {
        foreach (var p in products)
            p.Display();
    }

    // ---------------- CUSTOMER ----------------
    static void CustomerMenu()
    {
        while (true)
        {
            Console.WriteLine("\nCustomer Menu");
            Console.WriteLine("1. Order Product");
            Console.WriteLine("2. Back");

            int choice = int.Parse(Console.ReadLine());

            if (choice == 1)
                OrderProduct();
            else if (choice == 2)
                break;
        }
    }

    static void OrderProduct()
    {
        Console.Write("Enter Product Name: ");
        string name = Console.ReadLine();

        var product = products.FirstOrDefault(p => p.PName.ToLower() == name.ToLower());

        if (product == null)
        {
            Console.WriteLine("Product not found");
            return;
        }

        product.Display();

        Console.Write("Enter Quantity: ");
        int qty = int.Parse(Console.ReadLine());

        if (qty > product.QtyInStock)
        {
            Console.WriteLine("Not enough stock");
            return;
        }

        double total = qty * product.Price;

        // 50% discount (26 Jan)
        double finalAmount = total * 0.5;

        product.QtyInStock -= qty;

        GenerateBill(product, qty, total, finalAmount);
    }

    static void GenerateBill(Product p, int qty, double total, double finalAmount)
    {
        Console.WriteLine("\n----- BILL -----");
        Console.WriteLine("Brand: " + Product.Brand);
        Console.WriteLine("Product: " + p.PName);
        Console.WriteLine("Price: " + p.Price);
        Console.WriteLine("Quantity: " + qty);
        Console.WriteLine("Total: " + total);
        Console.WriteLine("Discount (50%): " + (total - finalAmount));
        Console.WriteLine("Final Amount: " + finalAmount);
        Console.WriteLine("----------------");
    }
}