using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Лабораторна робота №1");
        Console.WriteLine("Виконав: Сушко О. Ю. гр. ІПЗ-23-1");
        Console.WriteLine("Варіант 15");
        Console.WriteLine();
        Console.WriteLine("Введіть коефіцієнти a, b, c квадратного рівняння ax^2 + bx + c = 0.");

        if (double.TryParse(Console.ReadLine(), out double a) &&
            double.TryParse(Console.ReadLine(), out double b) &&
            double.TryParse(Console.ReadLine(), out double c))
        {
            double discriminant = b * b - 4 * a * c;

            Console.WriteLine($"Дискримінант: {discriminant}");

            if (discriminant > 0)
            {
                double x1 = (-b + Math.Sqrt(discriminant)) / (2 * a);
                double x2 = (-b - Math.Sqrt(discriminant)) / (2 * a);
                Console.WriteLine($"Розв'язки: x1 = {x1}, x2 = {x2}");
            }
            else if (discriminant == 0)
            {
                double x = -b / (2 * a);
                Console.WriteLine($"Розв'язок: x = {x}");
            }
            else
            {
                Console.WriteLine("Розв'язків немає.");
            }
        }
        else
        {
            Console.WriteLine("Помилка, введіть коефіцієнти a, b, c квадратного рівняння ax^2 + bx + c = 0.");
        }
    }
}
