using System;

public class Vehicle
{
    public string Brand { get; set; }
    public double RentalRatePerDay { get; set; }

    public virtual double CalculateRental(int days)
    {
        return RentalRatePerDay * days;
    }
}

public class Car : Vehicle
{
    public override double CalculateRental(int days)
    {
        return (RentalRatePerDay * days) + 500;
    }
}

public class Bike : Vehicle
{
    public override double CalculateRental(int days)
    {
        return (RentalRatePerDay * days) * 0.95;
    }
}

public class VehicleRentalApp
{
    public static void Run()
    {
        Console.Write("Enter Days: ");
        int days = int.Parse(Console.ReadLine());

        Vehicle car = new Car { RentalRatePerDay = 2000 };
        Vehicle bike = new Bike { RentalRatePerDay = 500 };

        Console.WriteLine("Car Rental = " + car.CalculateRental(days));
        Console.WriteLine("Bike Rental = " + bike.CalculateRental(days));
    }
}