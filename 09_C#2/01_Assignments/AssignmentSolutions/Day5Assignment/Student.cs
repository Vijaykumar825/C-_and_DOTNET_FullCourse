using System;
using System.Collections.Generic;
using System.Text;

namespace Day5Assignment
{
    public class Student
    {
        public string Name { get; set; }
        public int Marks { get; set; }

        public string GetGrade()
        {
            if (Marks < 0 || Marks > 100)
                return "Invalid";

            if (Marks >= 90) return "A";
            else if (Marks >= 75) return "B";
            else if (Marks >= 60) return "C";
            else if (Marks >= 40) return "D";
            else return "Fail";
        }

        public void Display()
        {
            Console.WriteLine($"Student: {Name}");
            Console.WriteLine($"Grade: {GetGrade()}");
        }
    }
}