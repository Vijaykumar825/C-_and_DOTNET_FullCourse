using System;

class ElectricityBill
{
    public static void Run()
    {
        Console.Write("Customer ID: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("Customer Name: ");
        string name = Console.ReadLine();

        Console.Write("Units: ");
        int units = int.Parse(Console.ReadLine());

        double charge = 0;

        if (units < 200)
            charge = units * 1.20;
        else if (units < 400)
            charge = units * 1.50;
        else if (units < 600)
            charge = units * 1.80;
        else
            charge = units * 2.00;

        double surcharge = charge > 400 ? charge * 0.15 : 0;

        double total = charge + surcharge;

        if (total < 100)
            total = 100;

        Console.WriteLine("\nID: " + id);
        Console.WriteLine("Name: " + name);
        Console.WriteLine("Units: " + units);
        Console.WriteLine("Charge: " + charge);
        Console.WriteLine("Surcharge: " + surcharge);
        Console.WriteLine("Total: " + total);
    }
}