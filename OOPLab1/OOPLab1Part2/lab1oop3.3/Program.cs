using System;

namespace ConsoleApp5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.Unicode;
            Console.WriteLine("Лабораторна робота №1");
            Console.WriteLine("Виконав: Сушко О. Ю. гр. ІПЗ-23-1");
            Console.WriteLine("Варіант 15");
            Console.WriteLine();

            Console.WriteLine("Введіть цілі числа по черзі. Для завершення введіть 0:");

            int evenCount = 0;
            int oddCount = 0;
            int positiveCount = 0;
            int negativeCount = 0;

            int number;
            do
            {
                string input = Console.ReadLine();
                if (!int.TryParse(input, out number))
                {
                    Console.WriteLine("Помилка введення значення. Введіть ціле число або 0 для завершення.");
                    continue;
                }

                if (number == 0)
                    break;

                if (number % 2 == 0)
                    evenCount++;
                else
                    oddCount++;

                if (number > 0)
                    positiveCount++;
                else if (number < 0)
                    negativeCount++;

            } while (true);

            Console.WriteLine($"Кількість парних чисел: {evenCount}");
            Console.WriteLine($"Кількість непарних чисел: {oddCount}");
            Console.WriteLine($"Кількість додатних чисел: {positiveCount}");
            Console.WriteLine($"Кількість від'ємних чисел: {negativeCount}");
        }
    }
}
