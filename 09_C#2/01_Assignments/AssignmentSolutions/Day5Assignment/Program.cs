using Day5Assignment;
using Day5Assignment;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("\n1. Student Grade");
            Console.WriteLine("2. Calculator");
            Console.WriteLine("3. Employee Bonus");
            Console.WriteLine("4. Number Analysis");
            Console.WriteLine("5. Exit");
            Console.Write("Choose: ");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Student s = new Student();
                    Console.Write("Enter Name: ");
                    s.Name = Console.ReadLine();
                    Console.Write("Enter Marks: ");
                    s.Marks = int.Parse(Console.ReadLine());
                    s.Display();
                    break;

                case 2:
                    Calculator c = new Calculator();
                    Console.Write("Enter A: ");
                    double a = double.Parse(Console.ReadLine());
                    Console.Write("Enter B: ");
                    double b = double.Parse(Console.ReadLine());
                    Console.Write("Enter Operator: ");
                    char op = Console.ReadLine()[0];

                    Console.WriteLine($"Result: {c.Calculate(a, b, op)}");
                    break;

                case 3:
                    Employee e = new Employee();
                    Console.Write("Enter Name: ");
                    e.Name = Console.ReadLine();
                    Console.Write("Enter Salary: ");
                    e.Salary = double.Parse(Console.ReadLine());
                    Console.Write("Enter Experience: ");
                    e.Experience = int.Parse(Console.ReadLine());
                    e.Display();
                    break;

                case 4:
                    NumberAnalysis n = new NumberAnalysis();
                    Console.Write("Enter N: ");
                    n.N = int.Parse(Console.ReadLine());
                    n.Analyze();
                    break;

                case 5:
                    return;

                default:
                    Console.WriteLine("Invalid choice");
                    break;
            }
        }
    }
}