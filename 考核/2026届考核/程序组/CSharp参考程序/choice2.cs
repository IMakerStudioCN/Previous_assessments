using System;

enum Color
{
    Red = 1,
    Green,
    Blue = 5,
    Yellow
}

class Program
{
    static void Main()
    {
        Console.WriteLine((int)Color.Yellow + (int)Color.Green);
    }
}
