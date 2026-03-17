using System;

namespace ConsoleApp3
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

            Console.WriteLine("Введіть ціле число N (> 0):");
            int N;
            while (!int.TryParse(Console.ReadLine(), out N) || N <= 0)
            {
                Console.WriteLine("Помилка введення значення. Введіть ціле число більше 0.");
            }

            Console.WriteLine("Введіть ціле число K (> 0):");
            int K;
            while (!int.TryParse(Console.ReadLine(), out K) || K <= 0)
            {
                Console.WriteLine("Помилка введення значення. Введіть ціле число більше 0.");
            }

            double sum = 0;
            for (int i = 1; i <= N; i++)
            {
                sum += Math.Pow(i, K);
            }

            Console.WriteLine($"Сума виразу 1^K + 2^K + ... + N^K дорівнює {sum:F3}");
        }
    }
}
