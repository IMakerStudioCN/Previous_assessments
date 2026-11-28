using System;

enum ItemType
{
    Food = 1,
    Daily,
    Digital
}

class Item
{
    public string Name { get; private set; }
    public double Price { get; private set; }
    public int Count { get; private set; }
    public ItemType Type { get; private set; }

    public Item(string name, double price, int count, ItemType type)
    {
        Name = name;
        Price = price;
        Count = count;
        Type = type;
    }

    public double Subtotal
    {
        get { return Price * Count; }
    }
}

class Cart
{
    private Item[] items;
    private int count;

    public Cart(int capacity)
    {
        items = new Item[capacity];
        count = 0;
    }

    public void Add(Item item)
    {
        items[count] = item;
        count++;
    }

    public double TotalPrice()
    {
        double total = 0;
        for (int i = 0; i < count; i++)
        {
            total += items[i].Subtotal;
        }
        return total;
    }

    public int CountOf(ItemType type)
    {
        int total = 0;
        for (int i = 0; i < count; i++)
        {
            if (items[i].Type == type)
            {
                total += items[i].Count;
            }
        }
        return total;
    }

    public Item MostExpensive()
    {
        Item best = items[0];
        for (int i = 1; i < count; i++)
        {
            if (items[i].Price > best.Price)
            {
                best = items[i];
            }
        }
        return best;
    }
}

class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        Cart cart = new Cart(n);

        for (int i = 0; i < n; i++)
        {
            string[] parts = Console.ReadLine().Split(' ');
            ItemType type = (ItemType)int.Parse(parts[3]);
            cart.Add(new Item(parts[0], double.Parse(parts[1]), int.Parse(parts[2]), type));
        }

        Console.WriteLine(cart.TotalPrice().ToString("F2"));
        Console.WriteLine(cart.CountOf(ItemType.Food) + " " + cart.CountOf(ItemType.Daily)
                          + " " + cart.CountOf(ItemType.Digital));
        Console.WriteLine(cart.MostExpensive().Name);
    }
}
