using System;

abstract class Shape
{
    public string Name { get; private set; }

    protected Shape(string name)
    {
        Name = name;
    }

    public abstract double GetArea();

    public virtual string Describe()
    {
        return Name + " 面积=" + GetArea().ToString("F2");
    }
}

class Circle : Shape
{
    private double radius;

    public Circle(double radius) : base("圆")
    {
        this.radius = radius;
    }

    public override double GetArea()
    {
        return Math.PI * radius * radius;
    }
}

class Rect : Shape
{
    private double width;
    private double height;

    public Rect(double width, double height) : base("矩形")
    {
        this.width = width;
        this.height = height;
    }

    public override double GetArea()
    {
        return width * height;
    }
}

class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        Shape[] shapes = new Shape[n];
        double total = 0;

        for (int i = 0; i < n; i++)
        {
            string[] parts = Console.ReadLine().Split(' ');
            if (int.Parse(parts[0]) == 1)
            {
                shapes[i] = new Circle(double.Parse(parts[1]));
            }
            else
            {
                shapes[i] = new Rect(double.Parse(parts[1]), double.Parse(parts[2]));
            }
        }

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine(shapes[i].Describe());
            total += shapes[i].GetArea();
        }
        Console.WriteLine(total.ToString("F2"));
    }
}
