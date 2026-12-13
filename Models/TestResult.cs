using System;

namespace ROC.Models
{
    public enum TestType
    {
        PreTest,
        PostTest,
        Training
    }

    public class TestResult
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public TestType Type { get; set; }
        public DateTime Date { get; set; }
        public int TotalQuestions { get; set; }
        public int CorrectAnswers { get; set; }
        public double Score { get; set; }
        public TimeSpan Duration { get; set; }

        public TestResult()
        {
            Date = DateTime.Now;
        }

        public void CalculateScore()
        {
            if (TotalQuestions > 0)
            {
                Score = (double)CorrectAnswers / TotalQuestions * 100.0;
            }
        }
    }
}
