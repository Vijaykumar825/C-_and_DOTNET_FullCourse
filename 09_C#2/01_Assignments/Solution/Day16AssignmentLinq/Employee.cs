using System;
using System.Collections.Generic;
using System.Text;

namespace Day16AssignmentLinq
{
    public abstract class Employee
    {
        public string Id { get; set; }   // FIXED → string instead of int
        public string Name { get; set; }
        public string ReportingManager { get; set; }

        public abstract void Display();
    }
}