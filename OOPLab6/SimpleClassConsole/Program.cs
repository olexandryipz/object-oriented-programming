using System;
using SimpleClassLibrary;

public class Program
{
    public static Entrant[] ReadEntrantsArray()
    {
        Console.WriteLine("Л.р. №6. Виконав: Сушко. О. Ю. гр. ІПЗ-23-1.");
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

            Console.Write("Введіть вартість оплати навчання за місяць (грн): ");
            double tuitionFeePerMonth = double.Parse(Console.ReadLine());

            entrants[i] = new Entrant(name, idNum, coursePoints, avgPoints, znoResults, tuitionFeePerMonth);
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

        Console.WriteLine($"Вартість навчання за місяць: {entrant.GetTuitionFeePerMonth()} грн");
        Console.WriteLine($"Вартість навчання за рік: {entrant.CalculateAnnualFee()} грн");
        Console.WriteLine($"Вартість навчання за весь період: {entrant.CalculateTotalFee()} грн");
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
        Console.WriteLine("\nАбітурієнти відсортовані за конкурсним балом:");
        PrintEntrants(entrants);

        SortEntrantsByName(entrants);
        Console.WriteLine("\nАбітурієнти відсортовані за ім'ям:");
        PrintEntrants(entrants);
    }
}
