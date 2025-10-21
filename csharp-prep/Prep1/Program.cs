using System;
using System.Net;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("What is your first name? ");
        string name = Console.ReadLine();

        Console.Write("What is your last name? ");
        String Lastname = Console.ReadLine();

        Console.WriteLine("Hello, " + Lastname + ", " + name + " " + Lastname + ".");
    
    }
}