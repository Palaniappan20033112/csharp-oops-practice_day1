using System;
using System.Collections.Generic;

// Encapsulation
class Student
{
    public string Name { get; set; }
    public int Marks { get; set; }

    public string GetGrade()
    {
        if (Marks >= 80) return "A";
        else if (Marks >= 60) return "B";
        else if (Marks >= 40) return "C";
        else return "Fail";
    }
}

// Abstraction
abstract class Employee
{
    public string Name { get; set; }

    public abstract double CalculateSalary();
}

// Inheritance + Polymorphism
class FullTimeEmployee : Employee
{
    public double MonthlySalary { get; set; }

    public override double CalculateSalary()
    {
        return MonthlySalary;
    }
}

class PartTimeEmployee : Employee
{
    public int HoursWorked { get; set; }
    public double HourRate { get; set; }

    public override double CalculateSalary()
    {
        return HoursWorked * HourRate;
    }
}

// Interface
interface INotification
{
    void Send(string message);
}

//  Interface Implementation
class EmailNotification : INotification
{
    public void Send(string message)
    {
        Console.WriteLine("Email Sent: " + message);
    }
}

class SMSNotification : INotification
{
    public void Send(string message)
    {
        Console.WriteLine("SMS Sent: " + message);
    }
}

// Polymorphism (Method Overriding)
class Shape
{
    public virtual void Draw()
    {
        Console.WriteLine("Drawing Shape");
    }
}

class Circle : Shape
{
    public override void Draw()
    {
        Console.WriteLine("Drawing Circle");
    }
}

class Square : Shape
{
    public override void Draw()
    {
        Console.WriteLine("Drawing Square");
    }
}

// Main Program
class Program
{
    static void Main()
    {
        // Encapsulation
        Console.WriteLine("---- Student ----");
        Student s = new Student { Name = "Palani", Marks = 75 };
        Console.WriteLine($"Name: {s.Name}, Grade: {s.GetGrade()}");

        // Inheritance + Polymorphism
        Console.WriteLine("\n---- Employees ----");
        Employee emp1 = new FullTimeEmployee { Name = "John", MonthlySalary = 50000 };
        Employee emp2 = new PartTimeEmployee { Name = "Sam", HoursWorked = 20, HourRate = 500 };

        Console.WriteLine($"{emp1.Name} Salary: {emp1.CalculateSalary()}");
        Console.WriteLine($"{emp2.Name} Salary: {emp2.CalculateSalary()}");

        // Polymorphism (Shapes)
        Console.WriteLine("\n---- Shapes ----");
        List<Shape> shapes = new List<Shape>
        {
            new Circle(),
            new Square()
        };

        foreach (var shape in shapes)
        {
            shape.Draw();
        }

        // Interface
        Console.WriteLine("\n---- Notifications ----");
        INotification email = new EmailNotification();
        INotification sms = new SMSNotification();

        email.Send("Hello via Email");
        sms.Send("Hello via SMS");
    }
}