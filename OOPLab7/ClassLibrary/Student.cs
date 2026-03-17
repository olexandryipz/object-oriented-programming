public class Student : Human
{
    public int Course { get; set; }
    public string Group { get; set; }
    public string Faculty { get; set; }
    public string University { get; set; }

    public Student() : base()
    {
        Course = 0;
        Group = "Unknown";
        Faculty = "Unknown";
        University = "Unknown";
    }

    public Student(string firstName, string lastName, DateTime dateOfBirth, int course, string group, string faculty, string university)
        : base(firstName, lastName, dateOfBirth)
    {
        Course = course;
        Group = group;
        Faculty = faculty;
        University = university;
    }

    public Student(Student other) : base(other)
    {
        Course = other.Course;
        Group = other.Group;
        Faculty = other.Faculty;
        University = other.University;
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        Console.WriteLine($"Курс: {Course}, Група: {Group}, Факультет: {Faculty}, ВНЗ: {University}");
    }
}
