using System;

public struct Worker
{
    public string Name;
    public int Year;
    public int Month;
    public Company WorkPlace;

    public Worker(string name, int year, int month, Company workPlace)
    {
        Name = name;
        Year = year;
        Month = month;
        WorkPlace = workPlace;
    }

    public int GetWorkExperience()
    {
        DateTime currentDate = DateTime.Now;
        int totalMonths = ((currentDate.Year - Year) * 12) + (currentDate.Month - Month);
        return totalMonths;
    }

    public double GetTotalMoney()
    {
        int monthsWorked = GetWorkExperience();
        return monthsWorked * WorkPlace.Salary;
    }
}

public struct Company
{
    public string Name;
    public string Position;
    public double Salary;

    public Company(string name, string position, double salary)
    {
        Name = name;
        Position = position;
        Salary = salary;
    }
}

public class Program
{
    public static Worker[] ReadWorkersArray()
    {
        Console.WriteLine("Л.р. №4. Виконав: Сушко Олександр Юрійович, гр. ІПЗ-23-1.");
        Console.WriteLine("Введіть кількість робітників:");
        int n = int.Parse(Console.ReadLine());

        Worker[] workers = new Worker[n];
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Введіть інформацію про робітника номер {i + 1}:");
            Console.Write("Ім'я: ");
            string name = Console.ReadLine();
            Console.Write("Рік, коли почав працювати: ");
            int year = int.Parse(Console.ReadLine());
            Console.Write("Місяць, коли почав працювати: ");
            int month = int.Parse(Console.ReadLine());
            Console.Write("Назва компанії: ");
            string companyName = Console.ReadLine();
            Console.Write("Посада: ");
            string position = Console.ReadLine();
            Console.Write("Заробітня плата: ");
            double salary = double.Parse(Console.ReadLine());

            workers[i] = new Worker(name, year, month, new Company(companyName, position, salary));
        }

        return workers;
    }

    static void Main(string[] args)
    {
        Worker[] workers = ReadWorkersArray();

        foreach (var worker in workers)
        {
            Console.WriteLine($"Працівник: {worker.Name}");
            Console.WriteLine($"Досвід роботи: {worker.GetWorkExperience()} місяців");
            Console.WriteLine($"Всього зароблено грошей: {worker.GetTotalMoney()} долларів");
            Console.WriteLine();
        }
    }
}