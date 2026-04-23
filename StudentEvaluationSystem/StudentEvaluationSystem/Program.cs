using System;
using System.Collections.Generic;

class Student
{
    public string Name;
    public int Marks;
    public int Attendance;
    public int Participation;
}

class Program
{
    // Delegate for evaluation
    delegate void StudentEvaluator(Student s);

    static void Main()
    {
        List<Student> students = new List<Student>();

        Console.Write("Enter number of students: ");
        int n = int.Parse(Console.ReadLine());

     
        for (int i = 0; i < n; i++)
        {
            Student s = new Student();

            Console.WriteLine($"\nEnter details for Student {i + 1}");

            Console.Write("Name: ");
            s.Name = Console.ReadLine();

            Console.Write("Marks: ");
            s.Marks = int.Parse(Console.ReadLine());

            Console.Write("Attendance (%): ");
            s.Attendance = int.Parse(Console.ReadLine());

            Console.Write("Participation (out of 10): ");
            s.Participation = int.Parse(Console.ReadLine());

            students.Add(s);
        }

        Console.WriteLine("\n--- Student Evaluation ---");

        // Anonymous Method: Calculate total + display
        StudentEvaluator evaluate = delegate (Student s)
        {
            int total = s.Marks + s.Attendance + s.Participation;

            Console.WriteLine("\nName: " + s.Name);
            Console.WriteLine("Total Score: " + total);

            if (total > 120)
                Console.WriteLine("Performance: Excellent");
            else if (total > 80)
                Console.WriteLine("Performance: Good");
            else
                Console.WriteLine("Performance: Average");
        };

        // Apply evaluation
        foreach (var s in students)
        {
            evaluate(s);
        }

        // Lambda: Eligibility check
        Predicate<Student> isEligible = s => s.Marks > 50;

        Console.WriteLine("\n--- Eligible Students (Marks > 50) ---");
        foreach (var s in students)
        {
            if (isEligible(s))
                Console.WriteLine(s.Name);
        }

        // Lambda: Filter top performers
        var topStudents = students.FindAll(s => s.Marks > 75);

        Console.WriteLine("\n--- Top Performers (Marks > 75) ---");
        foreach (var s in topStudents)
        {
            Console.WriteLine(s.Name);
        }

        Console.ReadLine();
    }
}
