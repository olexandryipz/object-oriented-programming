using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.Unicode;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        Console.WriteLine("Лабораторна робота №1.");
        Console.WriteLine("Виконав: Сушко О. Ю. група ІПЗ-23-1");
        Console.WriteLine("Варіант 15");
        Console.WriteLine("Завдання 1.");

        double x, y, z, r;

        Console.Write("Введіть дробове значення x = ");
        while (!double.TryParse(Console.ReadLine(), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out x))
        {
            Console.WriteLine("Помилка введення значення x. Будь-ласка повторіть введення значення ще раз!");
            Console.Write("Введіть дробове значення x = ");
        }

        Console.Write("Введіть дробове значення y = ");
        while (!double.TryParse(Console.ReadLine(), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out y))
        {
            Console.WriteLine("Помилка введення значення y. Будь-ласка повторіть введення значення ще раз!");
            Console.Write("Введіть дробове значення y = ");
        }

        Console.Write("Введіть дробове значення z = ");
        while (!double.TryParse(Console.ReadLine(), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out z))
        {
            Console.WriteLine("Помилка введення значення z. Будь-ласка повторіть введення значення ще раз!");
            Console.Write("Введіть дробове значення z = ");
        }

        r = (Math.Pow(x, (y + 1)) * Math.Exp(y - 1)) / ((1 + x * Math.Abs(Math.Tan(z))) * (1 + Math.Abs(y - x))) + (Math.Pow(Math.Abs(y - x), 2)) / 2 - (Math.Pow(Math.Abs(y - x), 3)) / 3;

        Console.WriteLine("Результат обчислення r = {0:F3}", r);
    }
}
