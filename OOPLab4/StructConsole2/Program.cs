using System;

public struct Info
{
    public string Name;
    public int[] Points;

    public double GetAverage()
    {
        double res = 0;
        for (int i = 0; i < Points.Length; i++)
            res += Points[i];
        res /= Points.Length;
        return res;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.Title = "Лабораторна робота №4";
        Console.SetWindowSize(100, 25);
        Console.BackgroundColor = ConsoleColor.White;
        Console.ForegroundColor = ConsoleColor.DarkBlue;
        Console.Clear();

        Console.WriteLine("Л.р. №4. Виконав: Сушко Олександр Юрійович, гр. ІПЗ-23-1.");
        Console.WriteLine("Введіть кількість структур Info:");
        int count = int.Parse(Console.ReadLine());

        Info[] arr = new Info[count];

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"Введіть дані для структури {i + 1}:");
            Console.Write("Ім'я: ");
            string name = Console.ReadLine();
            Console.Write("Кількість балів: ");
            string pointsStr = Console.ReadLine();
            string[] pointsArr = pointsStr.Split(' ');
            int[] points = Array.ConvertAll(pointsArr, int.Parse);

            arr[i] = new Info { Name = name, Points = points };
        }

        Array.Sort(arr, SortInfoByAveragePoints);

        Console.WriteLine("Відсортований масив:");
        foreach (var info in arr)
        {
            Console.WriteLine($"Ім'я: {info.Name}, Середній бал: {info.GetAverage()}");
        }

        Console.ResetColor();
    }

    public static int SortInfoByAveragePoints(Info a, Info b)
    {
        double avgA = a.GetAverage(), avgB = b.GetAverage();
        if (avgA > avgB)
            return 1;
        if (avgA < avgB)
            return -1;
        return 0;
    }
}
