using System;
using FractionLibrary;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FractionDemoApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Fraction f1 = new Fraction(1, 2);
            Fraction f2 = new Fraction(3, 4);

            Console.WriteLine($"f1: {f1}");
            Console.WriteLine($"f2: {f2}");

            Fraction sum = f1 + f2;
            Fraction difference = f1 - f2;
            Fraction product = f1 * f2;
            Fraction quotient = f1 / f2;

            Console.WriteLine($"f1 + f2 = {sum}");
            Console.WriteLine($"f1 - f2 = {difference}");
            Console.WriteLine($"f1 * f2 = {product}");
            Console.WriteLine($"f1 / f2 = {quotient}");

            Console.WriteLine($"-f1 = {-f1}");
            Console.WriteLine($"+f1 = {+f1}");

            Console.WriteLine($"f1 > f2: {f1 > f2}");
            Console.WriteLine($"f1 >= f2: {f1 >= f2}");
            Console.WriteLine($"f1 < f2: {f1 < f2}");
            Console.WriteLine($"f1 <= f2: {f1 <= f2}");
            Console.WriteLine($"f1 == f2: {f1 == f2}");
            Console.WriteLine($"f1 != f2: {f1 != f2}");

            double doubleF1 = (double)f1;
            Console.WriteLine($"(double)f1 = {doubleF1}");
        }
    }
}
