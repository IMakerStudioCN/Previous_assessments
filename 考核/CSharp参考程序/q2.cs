using System;

enum MonsterLevel
{
    Common = 1,
    Elite,
    Boss
}

class Monster
{
    public string Name { get; private set; }
    public MonsterLevel Level { get; private set; }
    public int Hp { get; private set; }

    public Monster(string name, MonsterLevel level, int hp)
    {
        Name = name;
        Level = level;
        Hp = hp;
    }

    public string GetLevelText()
    {
        switch (Level)
        {
            case MonsterLevel.Common:
                return "普通";
            case MonsterLevel.Elite:
                return "精英";
            case MonsterLevel.Boss:
                return "首领";
            default:
                return "未知";
        }
    }

    public string Describe()
    {
        return Name + "[" + GetLevelText() + "] HP=" + Hp;
    }
}

class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        Monster[] monsters = new Monster[n];
        int totalHp = 0;

        for (int i = 0; i < n; i++)
        {
            string[] parts = Console.ReadLine().Split(' ');
            MonsterLevel level = (MonsterLevel)int.Parse(parts[1]);
            int hp = int.Parse(parts[2]);

            monsters[i] = new Monster(parts[0], level, hp);
            totalHp += hp;
        }

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine(monsters[i].Describe());
        }
        Console.WriteLine(totalHp);
    }
}
