public class Applicant : Human
{
    public int ZNOScore { get; set; }
    public int EducationDocumentScore { get; set; }
    public string SchoolName { get; set; }

    public Applicant() : base()
    {
        ZNOScore = 0;
        EducationDocumentScore = 0;
        SchoolName = "Unknown";
    }

    public Applicant(string firstName, string lastName, DateTime dateOfBirth, int znoScore, int educationDocumentScore, string schoolName)
        : base(firstName, lastName, dateOfBirth)
    {
        ZNOScore = znoScore;
        EducationDocumentScore = educationDocumentScore;
        SchoolName = schoolName;
    }

    public Applicant(Applicant other) : base(other)
    {
        ZNOScore = other.ZNOScore;
        EducationDocumentScore = other.EducationDocumentScore;
        SchoolName = other.SchoolName;
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        Console.WriteLine($"Бал ЗНО: {ZNOScore}, Бал атестату: {EducationDocumentScore}, ЗОШ: {SchoolName}");
    }
}
