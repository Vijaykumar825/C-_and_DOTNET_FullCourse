using System;

namespace EmployeeApp
{
    public class PayrollEmployee : Employee
    {
        public DateTime JoiningDate { get; set; }
        public int Experience { get; set; }
        public double Basic { get; set; }

        public double DA { get; set; }
        public double HRA { get; set; }
        public double PF { get; set; }
        public double NetSalary { get; set; }

        public PayrollEmployee() { }

        public PayrollEmployee(int id, string name, string manager,
                               DateTime joinDate, int exp, double basic)
            : base(id, name, manager)
        {
            JoiningDate = joinDate;
            Experience = exp;
            Basic = basic;

            CalculateSalary();
        }

        public void CalculateSalary()
        {
            if (Experience > 10)
            {
                DA = Basic * 0.10;
                HRA = Basic * 0.085;
                PF = 6200;
            }
            else if (Experience > 7)
            {
                DA = Basic * 0.07;
                HRA = Basic * 0.065;
                PF = 4100;
            }
            else if (Experience > 5)
            {
                DA = Basic * 0.041;
                HRA = Basic * 0.038;
                PF = 1800;
            }
            else
            {
                DA = Basic * 0.019;
                HRA = Basic * 0.02;
                PF = 1200;
            }

            NetSalary = Basic + DA + HRA - PF;
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine("Joining Date : " + JoiningDate.ToShortDateString());
            Console.WriteLine("Experience   : " + Experience);
            Console.WriteLine("Basic Salary : " + Basic);
            Console.WriteLine("DA           : " + DA);
            Console.WriteLine("HRA          : " + HRA);
            Console.WriteLine("PF           : " + PF);
            Console.WriteLine("Net Salary   : " + NetSalary);
            Console.WriteLine("-----------------------------");
        }
    }
}