using System;

class Eligibility
{
    public static void Run()
    {
        Console.Write("Physics: ");
        int phy = int.Parse(Console.ReadLine());

        Console.Write("Chemistry: ");
        int chem = int.Parse(Console.ReadLine());

        Console.Write("Mathematics: ");
        int math = int.Parse(Console.ReadLine());

        int total = phy + chem + math;
        int mathPhy = math + phy;

        if ((math >= 65 && phy >= 55 && chem >= 50 && total >= 180)
            || (mathPhy >= 140))
        {
            Console.WriteLine("Eligible");
        }
        else
        {
            Console.WriteLine("Not Eligible");
        }
    }
}