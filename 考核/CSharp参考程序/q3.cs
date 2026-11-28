using System;

struct Vector2
{
    public double X;
    public double Y;

    public Vector2(double x, double y)
    {
        X = x;
        Y = y;
    }

    public Vector2 Add(Vector2 other)
    {
        return new Vector2(X + other.X, Y + other.Y);
    }

    public double Length()
    {
        return Math.Sqrt(X * X + Y * Y);
    }
}

class Program
{
    static void Main()
    {
        string[] p = Console.ReadLine().Split(' ');
        double x1 = double.Parse(p[0]);
        double y1 = double.Parse(p[1]);
        double x2 = double.Parse(p[2]);
        double y2 = double.Parse(p[3]);

        Vector2 v1 = new Vector2(x1, y1);
        Vector2 v2 = new Vector2(x2, y2);
        Vector2 v3 = v1.Add(v2);

        Console.WriteLine(v3.X.ToString("F2") + " " + v3.Y.ToString("F2"));
        Console.WriteLine(v3.Length().ToString("F2"));
    }
}
