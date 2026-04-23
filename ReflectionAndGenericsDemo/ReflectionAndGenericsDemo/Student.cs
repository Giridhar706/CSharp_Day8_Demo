using System;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }

    public void ShowDetails()
    {
        Console.WriteLine("Student Details Method Called");
    }
}
