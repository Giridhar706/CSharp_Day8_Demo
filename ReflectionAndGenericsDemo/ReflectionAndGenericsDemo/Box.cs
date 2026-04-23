using System;

public class Box<T>
{
    public T Value;

    public void Display()
    {
        Console.WriteLine("Stored Value: " + Value);
    }
}