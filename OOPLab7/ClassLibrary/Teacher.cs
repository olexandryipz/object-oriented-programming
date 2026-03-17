public class Teacher : Human
{
    public string Position { get; set; }
    public string Department { get; set; }
    public string University { get; set; }

    public Teacher() : base()
    {
        Position = "Unknown";
        Department = "Unknown";
        University = "Unknown";
    }

    public Teacher(string firstName, string lastName, DateTime dateOfBirth, string position, string department, string university)
        : base(firstName, lastName, dateOfBirth)
    {
        Position = position;
        Department = department;
        University = university;
    }

    public Teacher(Teacher other) : base(other)
    {
        Position = other.Position;
        Department = other.Department;
        University = other.University;
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        Console.WriteLine($"Посада: {Position}, Кафедра: {Department}, ВНЗ: {University}");
    }
}
