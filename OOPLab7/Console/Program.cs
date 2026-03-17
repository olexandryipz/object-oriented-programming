using System;
using System.Security.Cryptography;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Л.р.№7. Завдання 1. Виконав: Сушко О. Ю. гр. ІПЗ-23-1.");
        Human human = new Human("Олександр", "Сушко", new DateTime(2005, 9, 10));
        Human humanCopy = new Human(human);
        human.ShowInfo();
        Console.WriteLine();

        Applicant applicant = new Applicant("Олександр", "Сушко", new DateTime(2005, 9, 10), 170, 10, "№30");
        Applicant applicantCopy = new Applicant(applicant);
        applicant.ShowInfo();
        Console.WriteLine();

        Student student = new Student("Олександр", "Сушко", new DateTime(2005, 9, 10), 1, "ІПЗ-23-1", "ФІКТ", "Житомирська політехніка");
        Student studentCopy = new Student(student);
        student.ShowInfo();
        Console.WriteLine();

        Teacher teacher = new Teacher("Олексій", "Чижмотря", new DateTime(1975, 2, 28), "Старший викладач", "ФІКТ", "Житомирська політехніка");
        Teacher teacherCopy = new Teacher(teacher);
        teacher.ShowInfo();
        Console.WriteLine();

        LibraryUser libraryUser = new LibraryUser("Владислав", "Шевчук", new DateTime(2004, 10, 10), 523, new DateTime(2024, 5, 22), 10.50m);
        LibraryUser libraryUserCopy = new LibraryUser(libraryUser);
        libraryUser.ShowInfo();
    }
}
