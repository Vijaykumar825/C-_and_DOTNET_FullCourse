using System;

abstract class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Manager { get; set; }

    public abstract void Display();
}