using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Введіть кількість рядків матриці:");
        int n = int.Parse(Console.ReadLine());

        Console.WriteLine("Введіть кількість стовпців матриці:");
        int m = int.Parse(Console.ReadLine());

        Random rnd = new Random();

        double min = -158.403;
        double max = 123.908;

        double[,] matrix = new double[n, m];

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                matrix[i, j] = Math.Round(min + (max - min) * rnd.NextDouble(), 3);
            }
        }

        Console.WriteLine("Початкова матриця:");
        PrintMatrix(matrix);

        double[] maxInColumns = new double[m];
        for (int j = 0; j < m; j++)
        {
            double maxInColumn = double.MinValue;
            for (int i = 0; i < n; i++)
            {
                if (matrix[i, j] > maxInColumn)
                {
                    maxInColumn = matrix[i, j];
                }
            }
            maxInColumns[j] = maxInColumn;
        }
        double minAmongMax = maxInColumns[0];
        foreach (double maxInColumn in maxInColumns)
        {
            if (maxInColumn < minAmongMax)
            {
                minAmongMax = maxInColumn;
            }
        }
        Console.WriteLine($"Найменший серед найбільших елементів у кожному стовпці: {minAmongMax}");

        Console.WriteLine("Введіть кількість позицій для циклічного зсуву:");
        int k = int.Parse(Console.ReadLine());
        for (int i = 0; i < n; i++)
        {
            if (i % 2 != 0)
            {
                ShiftRow(matrix, i, k);
            }
        }

        Console.WriteLine($"Матриця після циклічного зсуву на {k} позицій непарних рядків:");
        PrintMatrix(matrix);
    }

    static void PrintMatrix(double[,] matrix)
    {
        int n = matrix.GetLength(0);
        int m = matrix.GetLength(1);
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                Console.Write($"{matrix[i, j],10}");
            }
            Console.WriteLine();
        }
    }

    static void ShiftRow(double[,] matrix, int rowIndex, int positions)
    {
        int n = matrix.GetLength(0);
        int m = matrix.GetLength(1);
        positions %= m;
        double[] temp = new double[m];
        for (int j = 0; j < m; j++)
        {
            temp[(j + positions) % m] = matrix[rowIndex, j];
        }
        for (int j = 0; j < m; j++)
        {
            matrix[rowIndex, j] = temp[j];
        }
    }
}
