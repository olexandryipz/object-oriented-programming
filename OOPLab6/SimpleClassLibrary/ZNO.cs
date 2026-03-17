namespace SimpleClassLibrary
{
    public class ZNO
    {
        protected string Subject;
        protected double Points;

        public ZNO()
        {
            Subject = "";
            Points = 0.0;
        }

        public ZNO(string subject, double points)
        {
            Subject = subject;
            Points = points;
        }

        public ZNO(ZNO zno)
        {
            Subject = zno.Subject;
            Points = zno.Points;
        }

        public string GetSubject() => Subject;

        public void SetSubject(string subject) => Subject = subject;

        public double GetPoints() => Points;

        public void SetPoints(double points) => Points = points;
    }
}