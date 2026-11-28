using System;

class BankAccount
{
    private double balance;
    private static int count = 0;

    public static int Count
    {
        get { return count; }
    }

    public BankAccount(double initial)
    {
        balance = initial < 0 ? 0 : initial;
        count++;
    }

    public double Balance
    {
        get { return balance; }
    }

    public bool Deposit(double amount)
    {
        if (amount <= 0)
        {
            return false;
        }
        balance += amount;
        return true;
    }

    public bool Withdraw(double amount)
    {
        if (amount <= 0 || amount > balance)
        {
            return false;
        }
        balance -= amount;
        return true;
    }
}

class Program
{
    static void Main()
    {
        string[] first = Console.ReadLine().Split(' ');
        BankAccount[] accounts = new BankAccount[2];
        accounts[0] = new BankAccount(double.Parse(first[0]));
        accounts[1] = new BankAccount(double.Parse(first[1]));

        int n = int.Parse(Console.ReadLine());
        for (int i = 0; i < n; i++)
        {
            string[] parts = Console.ReadLine().Split(' ');
            int index = int.Parse(parts[0]) - 1;
            string op = parts[1];
            double amount = double.Parse(parts[2]);

            bool ok;
            if (op == "D")
            {
                ok = accounts[index].Deposit(amount);
            }
            else
            {
                ok = accounts[index].Withdraw(amount);
            }

            if (ok)
            {
                Console.WriteLine(accounts[index].Balance.ToString("F2"));
            }
            else
            {
                Console.WriteLine("invalid");
            }
        }

        Console.WriteLine("账户总数：" + BankAccount.Count);
    }
}
