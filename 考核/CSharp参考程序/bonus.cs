using System;

abstract class Animal
{
    public string Name { get; private set; }

    public Animal(string name)
    {
        Name = name;
    }

    public abstract string Speak();

    public void Show()
    {
        Console.WriteLine(Name + "：" + Speak());
    }
}

class Dog : Animal
{
    public Dog(string name) : base(name)
    {
    }

    public override string Speak()
    {
        return "汪汪";
    }
}

class Cat : Animal
{
    public Cat(string name) : base(name)
    {
    }

    public override string Speak()
    {
        return "喵喵";
    }
}

class Program
{
    static void Main()
    {
        Animal[] zoo = new Animal[2];
        zoo[0] = new Dog("大黄");
        zoo[1] = new Cat("咪咪");

        foreach (Animal a in zoo)
        {
            a.Show();
        }
    }
}
