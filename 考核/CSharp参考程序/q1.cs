using System;

class Rectangle
{
    private double width;
    private double height;

    public Rectangle(double width, double height)
    {
        this.width = width <= 0 ? 1 : width;
        this.height = height <= 0 ? 1 : height;
    }

    public double Width
    {
        get { return width; }
    }

    public double Height
    {
        get { return height; }
    }

    public double Area
    {
        get { return width * height; }
    }

    public double Perimeter
    {
        get { return 2 * (width + height); }
    }

    public bool IsSquare()
    {
        return width == height;
    }
}

class Program
{
    static void Main()
    {
        string[] parts = Console.ReadLine().Split(' ');
        double w = double.Parse(parts[0]);
        double h = double.Parse(parts[1]);

        Rectangle r = new Rectangle(w, h);

        Console.WriteLine(r.Area.ToString("F2") + " " + r.Perimeter.ToString("F2"));
        Console.WriteLine(r.IsSquare() ? "YES" : "NO");
    }
}
