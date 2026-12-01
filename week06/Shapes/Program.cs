using System;

class Program
{
    static void Main(string[] args)
    {
        Square square = new Square("blue", 5);
        Console.WriteLine("Square color: " + square.GetColor());
        Console.WriteLine("Square area: " + square.GetArea());
       
    }
}