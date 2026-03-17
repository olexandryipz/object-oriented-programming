using System;

namespace SimpleClassLibrary
{
    public class Entrant
    {
        protected string Name;
        protected int IdNum;
        protected double CoursePoints;
        protected double AvgPoints;
        protected ZNO[] ZNOResults;
        protected double TuitionFeePerMonth;

        public Entrant()
        {
            Name = "";
            IdNum = 0;
            CoursePoints = 0.0;
            AvgPoints = 0.0;
            ZNOResults = new ZNO[0];
            TuitionFeePerMonth = 0.0;
        }

        public Entrant(string name, int idNum, double coursePoints, double avgPoints, ZNO[] znoResults, double tuitionFeePerMonth)
        {
            Name = name;
            IdNum = idNum;
            CoursePoints = coursePoints;
            AvgPoints = avgPoints;
            ZNOResults = znoResults;
            TuitionFeePerMonth = tuitionFeePerMonth;
        }

        public Entrant(Entrant entrant)
        {
            Name = entrant.Name;
            IdNum = entrant.IdNum;
            CoursePoints = entrant.CoursePoints;
            AvgPoints = entrant.AvgPoints;
            ZNOResults = entrant.ZNOResults;
            TuitionFeePerMonth = entrant.TuitionFeePerMonth;
        }

        public string GetName() => Name;

        public void SetName(string name) => Name = name;

        public int GetIdNum() => IdNum;

        public void SetIdNum(int idNum) => IdNum = idNum;

        public double GetCoursePoints() => CoursePoints;

        public void SetCoursePoints(double coursePoints) => CoursePoints = coursePoints;

        public double GetAvgPoints() => AvgPoints;

        public void SetAvgPoints(double avgPoints) => AvgPoints = avgPoints;

        public ZNO[] GetZNOResults() => ZNOResults;

        public void SetZNOResults(ZNO[] znoResults) => ZNOResults = znoResults;

        public double GetTuitionFeePerMonth() => TuitionFeePerMonth;

        public void SetTuitionFeePerMonth(double tuitionFeePerMonth) => TuitionFeePerMonth = tuitionFeePerMonth;

        public double GetCompMark()
        {
            if (ZNOResults.Length < 3)
                return 0.0;

            double compMark = CoursePoints * 0.05 + AvgPoints * 0.10;

            Array.Sort(ZNOResults, (x, y) => y.GetPoints().CompareTo(x.GetPoints()));

            for (int i = 0; i < 3; i++)
            {
                compMark += ZNOResults[i].GetPoints() * (i == 0 ? 0.25 : i == 1 ? 0.40 : 0.20);
            }

            return compMark;
        }

        public string GetBestSubject()
        {
            string bestSubject = "";
            double maxPoints = 0.0;

            foreach (ZNO zno in ZNOResults)
            {
                if (zno.GetPoints() > maxPoints)
                {
                    maxPoints = zno.GetPoints();
                    bestSubject = zno.GetSubject();
                }
            }

            return bestSubject;
        }

        public string GetWorstSubject()
        {
            string worstSubject = "";
            double minPoints = double.MaxValue;

            foreach (ZNO zno in ZNOResults)
            {
                if (zno.GetPoints() < minPoints)
                {
                    minPoints = zno.GetPoints();
                    worstSubject = zno.GetSubject();
                }
            }

            return worstSubject;
        }

        public double CalculateAnnualFee() => TuitionFeePerMonth * 10;

        public double CalculateTotalFee() => TuitionFeePerMonth * 40;
    }
}
