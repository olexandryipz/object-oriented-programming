using System;
using System.Collections.Generic;

namespace ConsoleApp
{
    class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public override string ToString()
        {
            return $"Ім'я: {Name}, Вік: {Age}";
        }
    }

    class Program
    {
        static List<Person> people = new List<Person>();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Меню:");
                Console.WriteLine("1. Додати людину");
                Console.WriteLine("2. Показати людей");
                Console.WriteLine("3. Відсортувати людей за віком");
                Console.WriteLine("4. Вихід");
                Console.Write("Введіть свій вибір: ");

                int choice;
                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Помилка. Введіть число.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        AddPerson();
                        break;
                    case 2:
                        DisplayPeople();
                        break;
                    case 3:
                        SortPeopleByAge();
                        break;
                    case 4:
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Помилка. Введіть число між 1 і 4.");
                        break;
                }
            }
        }

        static void AddPerson()
        {
            Console.Write("Введіть ім'я: ");
            string name = Console.ReadLine();

            int age;
            while (true)
            {
                Console.Write("Введіть вік: ");
                if (!int.TryParse(Console.ReadLine(), out age))
                {
                    Console.WriteLine("Помилка. Введіть цифру.");
                    continue;
                }
                break;
            }

            people.Add(new Person(name, age));
            Console.WriteLine("Людина успішно додана..");
        }

        static void DisplayPeople()
        {
            if (people.Count == 0)
            {
                Console.WriteLine("Немає людей для показу.");
                return;
            }

            Console.WriteLine("Люди:");
            foreach (var person in people)
            {
                Console.WriteLine(person);
            }
        }

        static void SortPeopleByAge()
        {
            people.Sort((x, y) => x.Age.CompareTo(y.Age));
            Console.WriteLine("Люди відсортовані за віком:");
        }
    }
}
