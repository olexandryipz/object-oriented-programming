using System;

public class Entrant
{
    protected string Name;
    protected int IdNum;
    protected double CoursePoints;
    protected double AvgPoints;
    protected ZNO[] ZNOResults;

    public Entrant()
    {
        Name = "";
        IdNum = 0;
        CoursePoints = 0.0;
        AvgPoints = 0.0;
        ZNOResults = new ZNO[0];
    }

    public Entrant(string name, int idNum, double coursePoints, double avgPoints, ZNO[] znoResults)
    {
        Name = name;
        IdNum = idNum;
        CoursePoints = coursePoints;
        AvgPoints = avgPoints;
        ZNOResults = znoResults;
    }

    public Entrant(Entrant entrant)
    {
        Name = entrant.Name;
        IdNum = entrant.IdNum;
        CoursePoints = entrant.CoursePoints;
        AvgPoints = entrant.AvgPoints;
        ZNOResults = entrant.ZNOResults;
    }

    public string GetName()
    {
        return Name;
    }

    public void SetName(string name)
    {
        Name = name;
    }

    public int GetIdNum()
    {
        return IdNum;
    }

    public void SetIdNum(int idNum)
    {
        IdNum = idNum;
    }

    public double GetCoursePoints()
    {
        return CoursePoints;
    }

    public void SetCoursePoints(double coursePoints)
    {
        CoursePoints = coursePoints;
    }

    public double GetAvgPoints()
    {
        return AvgPoints;
    }

    public void SetAvgPoints(double avgPoints)
    {
        AvgPoints = avgPoints;
    }

    public ZNO[] GetZNOResults()
    {
        return ZNOResults;
    }

    public void SetZNOResults(ZNO[] znoResults)
    {
        ZNOResults = znoResults;
    }

    public double GetCompMark()
    {
        if (ZNOResults.Length < 3)
            return 0.0;

        double compMark = CoursePoints * 0.05 + AvgPoints * 0.10;

        Array.Sort(ZNOResults, (x, y) => y.GetPoints().CompareTo(x.GetPoints()));

        for (int i = 0; i < 3; i++)
        {
            compMark += ZNOResults[i].GetPoints() * (i == 0 ? 0.25 : i == 1 ? 0.40 : 0.20);
        }

        return compMark;
    }

    public string GetBestSubject()
    {
        string bestSubject = "";
        double maxPoints = 0.0;

        foreach (ZNO zno in ZNOResults)
        {
            if (zno.GetPoints() > maxPoints)
            {
                maxPoints = zno.GetPoints();
                bestSubject = zno.GetSubject();
            }
        }

        return bestSubject;
    }

    public string GetWorstSubject()
    {
        string worstSubject = "";
        double minPoints = double.MaxValue;

        foreach (ZNO zno in ZNOResults)
        {
            if (zno.GetPoints() < minPoints)
            {
                minPoints = zno.GetPoints();
                worstSubject = zno.GetSubject();
            }
        }

        return worstSubject;
    }
}

public class ZNO
{
    protected string Subject;
    protected double Points;

    public ZNO()
    {
        Subject = "";
        Points = 0.0;
    }

    public ZNO(string subject, double points)
    {
        Subject = subject;
        Points = points;
    }

    public ZNO(ZNO zno)
    {
        Subject = zno.Subject;
        Points = zno.Points;
    }

    public string GetSubject()
    {
        return Subject;
    }

    public void SetSubject(string subject)
    {
        Subject = subject;
    }

    public double GetPoints()
    {
        return Points;
    }

    public void SetPoints(double points)
    {
        Points = points;
    }
}

public class Program
{
    public static Entrant[] ReadEntrantsArray()
    {
        Console.WriteLine("Л.р. №5. Виконав: Сушко. О. Ю. гр. ІПЗ-23-1.");
        Console.WriteLine("Введіть кількість абітурієнтів:");
        int n = int.Parse(Console.ReadLine());
        Entrant[] entrants = new Entrant[n];

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Введіть інформацію для абітурієнта номер {i + 1}:");
            Console.Write("Прізвище та ініціали абітурієнта: ");
            string name = Console.ReadLine();
            Console.Write("Ідентифікаційний код абітурієнта: ");
            int idNum = int.Parse(Console.ReadLine());
            Console.Write("Введіть бали за підготовчі курси: ");
            double coursePoints = double.Parse(Console.ReadLine());
            Console.Write("Введіть бал атестату: ");
            double avgPoints = double.Parse(Console.ReadLine());
            Console.Write("Введіть кількість предметів ЗНО: ");
            int znoCount = int.Parse(Console.ReadLine());
            ZNO[] znoResults = new ZNO[znoCount];

            for (int j = 0; j < znoCount; j++)
            {
                Console.Write($"Введіть предмет номер {j + 1}: ");
                string subject = Console.ReadLine();
                Console.Write($"Результат предмету номер {j + 1}: ");
                double points = double.Parse(Console.ReadLine());
                znoResults[j] = new ZNO(subject, points);
            }

            entrants[i] = new Entrant(name, idNum, coursePoints, avgPoints, znoResults);
        }

        return entrants;
    }

    public static void PrintEntrant(Entrant entrant)
    {
        Console.WriteLine($"Ім'я та ініціали абітурієнта: {entrant.GetName()}");
        Console.WriteLine($"Ідентифікаційний код абітурієнта: {entrant.GetIdNum()}");
        Console.WriteLine($"Бали за підготовчі курси: {entrant.GetCoursePoints()}");
        Console.WriteLine($"Бал атестату: {entrant.GetAvgPoints()}");

        Console.WriteLine("ZNO Results:");
        foreach (ZNO zno in entrant.GetZNOResults())
        {
            Console.WriteLine($"Предмет: {zno.GetSubject()}, Оцінка: {zno.GetPoints()}");
        }

        Console.WriteLine($"Конкурсний бал: {entrant.GetCompMark()}");
        Console.WriteLine($"Найкращий предмет: {entrant.GetBestSubject()}");
        Console.WriteLine($"Найгірший предмет: {entrant.GetWorstSubject()}");
    }

    public static void PrintEntrants(Entrant[] entrants)
    {
        foreach (Entrant entrant in entrants)
        {
            PrintEntrant(entrant);
            Console.WriteLine();
        }
    }

    public static void GetEntrantsInfo(Entrant[] entrants, out double highestMark, out double lowestMark)
    {
        highestMark = double.MinValue;
        lowestMark = double.MaxValue;

        foreach (Entrant entrant in entrants)
        {
            double compMark = entrant.GetCompMark();

            if (compMark > highestMark)
                highestMark = compMark;

            if (compMark < lowestMark)
                lowestMark = compMark;
        }
    }

    public static void SortEntrantsByPoints(Entrant[] entrants)
    {
        Array.Sort(entrants, (x, y) => y.GetCompMark().CompareTo(x.GetCompMark()));
    }

    public static void SortEntrantsByName(Entrant[] entrants)
    {
        Array.Sort(entrants, (x, y) =>
        {
            int result = string.Compare(x.GetName(), y.GetName(), StringComparison.Ordinal);
            return result != 0 ? result : y.GetCompMark().CompareTo(x.GetCompMark());
        });
    }

    static void Main(string[] args)
    {
        Entrant[] entrants = ReadEntrantsArray();

        Console.WriteLine("\nІнформація про абітурієнтів: ");
        PrintEntrants(entrants);

        double highestMark, lowestMark;
        GetEntrantsInfo(entrants, out highestMark, out lowestMark);
        Console.WriteLine($"\nНайвищий конкурсний бал: {highestMark}");
        Console.WriteLine($"Найнижчий конкурсний бал: {lowestMark}");

        SortEntrantsByPoints(entrants);
        Console.WriteLine("\nАбітурієнти відсортовані за конкурсним балом::");
        PrintEntrants(entrants);

        SortEntrantsByName(entrants);
        Console.WriteLine("\nАбітурієнти відсортовані за ім'ям:");
        PrintEntrants(entrants);
    }
}
