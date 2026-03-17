public class Human
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime DateOfBirth { get; set; }

    public Human()
    {
        FirstName = "Unknown";
        LastName = "Unknown";
        DateOfBirth = DateTime.MinValue;
    }

    public Human(string firstName, string lastName, DateTime dateOfBirth)
    {
        FirstName = firstName;
        LastName = lastName;
        DateOfBirth = dateOfBirth;
    }

    public Human(Human other)
    {
        FirstName = other.FirstName;
        LastName = other.LastName;
        DateOfBirth = other.DateOfBirth;
    }

    public virtual void ShowInfo()
    {
        Console.WriteLine($"Ім'я, прізвище: {FirstName} {LastName}, Дата народження: {DateOfBirth.ToShortDateString()}");
    }
}
