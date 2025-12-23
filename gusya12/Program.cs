using System;

class Program
{
    static void Main(string[] args)
    {
        Printer p = new Printer();
        p.Print("Hello");
        p.Print("Hi", 3);
    }
}

class Printer
{
    public void Print(string text)
    {
        Console.WriteLine(text);
    }

    public void Print(string text, int repeat)
    {
        for (int i = 0; i < repeat; i++)
            Console.WriteLine(text);
    }
}
