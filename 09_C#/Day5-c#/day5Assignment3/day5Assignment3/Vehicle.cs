using System;

class Vehicle
{
    public string Brand { get; set; }
    public double RentalRatePerDay { get; set; }

    public virtual double CalculateRental(int days)
    {
        return RentalRatePerDay * days;
    }
}

class Car : Vehicle
{
    public override double CalculateRental(int days)
    {
        return (RentalRatePerDay * days) + 500;
    }
}

class Bike : Vehicle
{
    public override double CalculateRental(int days)
    {
        double total = RentalRatePerDay * days;
        return total - (total * 0.05);
    }
}

class VehicleDemo
{
    public static void Run()
    {
        Car car = new Car();

        Console.Write("Enter Rate Per Day: ");
        car.RentalRatePerDay = double.Parse(Console.ReadLine());

        Console.Write("Enter Days: ");
        int days = int.Parse(Console.ReadLine());

        Console.WriteLine("Total Rental = " + car.CalculateRental(days));
    }
}