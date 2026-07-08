using System;

namespace EmployeeApp
{
    public class ContractEmployee : Employee
    {
        public DateTime ContractDate { get; set; }
        public int Duration { get; set; }
        public double Charges { get; set; }

        public ContractEmployee() { }

        public ContractEmployee(int id, string name, string manager,
                                DateTime date, int duration, double charges)
            : base(id, name, manager)
        {
            ContractDate = date;
            Duration = duration;
            Charges = charges;
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine("Contract Date : " + ContractDate.ToShortDateString());
            Console.WriteLine("Duration      : " + Duration + " months");
            Console.WriteLine("Charges       : " + Charges);
            Console.WriteLine("-----------------------------");
        }
    }
}