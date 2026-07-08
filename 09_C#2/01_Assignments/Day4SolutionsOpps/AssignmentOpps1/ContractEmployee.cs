using System;

class ContractEmployee : Employee
{
    public DateTime ContractDate { get; set; }
    public int Duration { get; set; } // months
    public double Charges { get; set; }

    public override void Display()
    {
        Console.WriteLine("\n--- Contract Employee ---");
        Console.WriteLine($"ID: {Id}, Name: {Name}, Manager: {Manager}");
        Console.WriteLine($"Contract Date: {ContractDate.ToShortDateString()}");
        Console.WriteLine($"Duration: {Duration} months");
        Console.WriteLine($"Charges: {Charges}");
    }
}