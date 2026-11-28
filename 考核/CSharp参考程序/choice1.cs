using System;

struct Point
{
    public int X;
}

class Box
{
    public int X;
}

class Program
{
    static void Main()
    {
        Point p1 = new Point();
        p1.X = 1;
        Point p2 = p1;
        p2.X = 2;

        Box b1 = new Box();
        b1.X = 1;
        Box b2 = b1;
        b2.X = 2;

        Console.WriteLine(p1.X + " " + b1.X);
    }
}
