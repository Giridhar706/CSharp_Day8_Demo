using System;
using System.Reflection;

class Program
{
    // US3 - Generic Method
    public static void PrintData<T>(T data)
    {
        Console.WriteLine("You entered: " + data);
    }

    // US4 - ref keyword
    public static void UpdateValue(ref int num)
    {
        num = num + 10;
    }

    // US5 - out keyword
    public static void GetValues(out int result, out string message)
    {
        result = 100;
        message = "Operation Successful";
    }

    static void Main()
    {

        Console.WriteLine("\n--- Reflection Demo ---");

        Type type = typeof(Student);

        Console.WriteLine("Class Name: " + type.Name);

        Console.WriteLine("\nProperties:");
        foreach (var prop in type.GetProperties())
        {
            Console.WriteLine(prop.Name);
        }

        Console.WriteLine("\nMethods:");
        foreach (var method in type.GetMethods())
        {
            Console.WriteLine(method.Name);
        }

        Console.WriteLine("\n--- Generic Class Demo ---");

        Box<int> intBox = new Box<int>();
        Console.Write("Enter an integer: ");
        intBox.Value = Convert.ToInt32(Console.ReadLine());
        intBox.Display();

        Box<string> strBox = new Box<string>();
        Console.Write("Enter a string: ");
        strBox.Value = Console.ReadLine();
        strBox.Display();

       
        Console.WriteLine("\n--- Generic Method Demo ---");

        Console.Write("Enter any value: ");
        string input = Console.ReadLine();
        PrintData(input);

        
        Console.WriteLine("\n--- ref Keyword Demo ---");

        Console.Write("Enter a number: ");
        int num = Convert.ToInt32(Console.ReadLine());

        UpdateValue(ref num);

        Console.WriteLine("Updated Value: " + num);

        
        Console.WriteLine("\n--- out Keyword Demo ---");

        int result;
        string message;

        GetValues(out result, out message);

        Console.WriteLine("Result: " + result);
        Console.WriteLine("Message: " + message);
    }
}
