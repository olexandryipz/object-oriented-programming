public class LibraryUser : Human
{
    public int TicketNumber { get; set; }
    public DateTime IssueDate { get; set; }
    public decimal MonthlyFee { get; set; }

    public LibraryUser() : base()
    {
        TicketNumber = 0;
        IssueDate = DateTime.MinValue;
        MonthlyFee = 0.0m;
    }

    public LibraryUser(string firstName, string lastName, DateTime dateOfBirth, int ticketNumber, DateTime issueDate, decimal monthlyFee)
        : base(firstName, lastName, dateOfBirth)
    {
        TicketNumber = ticketNumber;
        IssueDate = issueDate;
        MonthlyFee = monthlyFee;
    }

    public LibraryUser(LibraryUser other) : base(other)
    {
        TicketNumber = other.TicketNumber;
        IssueDate = other.IssueDate;
        MonthlyFee = other.MonthlyFee;
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        Console.WriteLine($"Номер квитка: {TicketNumber}, Дата видачі: {IssueDate.ToShortDateString()}, Щомісячний внесок: {MonthlyFee}");
    }
}
