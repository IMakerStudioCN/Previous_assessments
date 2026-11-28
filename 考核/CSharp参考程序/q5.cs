using System;

class Student
{
    public string Name { get; private set; }
    public int Score { get; private set; }

    public Student(string name, int score)
    {
        Name = name;
        Score = score;
    }
}

class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        Student[] students = new Student[n];
        double sum = 0;

        for (int i = 0; i < n; i++)
        {
            string[] parts = Console.ReadLine().Split(' ');
            students[i] = new Student(parts[0], int.Parse(parts[1]));
            sum += students[i].Score;
        }

        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - 1 - i; j++)
            {
                if (students[j].Score < students[j + 1].Score)
                {
                    Student t = students[j];
                    students[j] = students[j + 1];
                    students[j + 1] = t;
                }
            }
        }

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine(students[i].Name + " " + students[i].Score);
        }
        Console.WriteLine((sum / n).ToString("F1"));
    }
}
