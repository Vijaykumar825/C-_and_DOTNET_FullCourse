using System;

public class StudentGradeEvaluator
{
    public static void Run()
    {
        Console.Write("Enter Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Marks: ");
        int marks = int.Parse(Console.ReadLine());

        if (marks < 0 || marks > 100)
        {
            Console.WriteLine("Invalid Marks");
            return;
        }

        if (marks >= 90)
            Console.WriteLine($"Student: {name}\nGrade: A");
        else if (marks >= 75)
            Console.WriteLine($"Student: {name}\nGrade: B");
        else if (marks >= 60)
            Console.WriteLine($"Student: {name}\nGrade: C");
        else if (marks >= 40)
            Console.WriteLine($"Student: {name}\nGrade: D");
        else
            Console.WriteLine($"Student: {name}\nGrade: Fail");
    }
}