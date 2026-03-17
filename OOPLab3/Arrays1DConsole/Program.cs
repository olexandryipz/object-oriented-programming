using System;

namespace Arrays1DConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.Unicode;
            double min = -108.005, max = 5.103;
            int number;
            bool converted;
            Console.WriteLine("Л.р. №3. Виконав: Сушко О. Ю. гр. ІПЗ-23-1. Варіант 15.");
            Console.WriteLine("Введіть розмір масиву");
            do
            {
                converted = int.TryParse(Console.ReadLine(), out number);
                if (!converted)
                {
                    Console.WriteLine("Invalid input");
                }
            } while (!converted);
            double[] array = new double[number];
            Random random = new Random();
            for (int index = 0; index < number; index++)
            {
                array[index] = min + (max - min) * random.NextDouble();
            }
            for (int i = 0; i < number; i++)
            {
                Console.WriteLine($"{array[i].ToString("F3")} ");
            }

            double minValue = array[0];
            double maxValue = array[0];
            int minIndex = 0;
            int maxIndex = 0;
            for (int i = 1; i < number; i++)
            {
                if (array[i] < minValue)
                {
                    minValue = array[i];
                    minIndex = i;
                }
                else if (array[i] > maxValue)
                {
                    maxValue = array[i];
                    maxIndex = i;
                }
            }

            int sumIndexes = 0;
            int startIndex = Math.Min(minIndex, maxIndex) + 1;
            int endIndex = Math.Max(minIndex, maxIndex);
            for (int i = startIndex; i < endIndex; i++)
            {
                sumIndexes += i;
            }
            Console.WriteLine($"Сума індексів елементів між мінімальним ({minValue.ToString("F3")}) та максимальним ({maxValue.ToString("F3")}) елементами: {sumIndexes}");

            Array.Reverse(array, Math.Min(minIndex, maxIndex), Math.Abs(minIndex - maxIndex) + 1);

            Console.WriteLine("Масив після зміни порядку:");
            for (int i = 0; i < number; i++)
            {
                Console.WriteLine($"{array[i].ToString("F3")} ");
            }
        }
    }
}