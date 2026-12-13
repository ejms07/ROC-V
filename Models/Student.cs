using System;

namespace ROC.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Rank { get; set; }
        public int UnitId { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public bool HasCompletedPreTest { get; set; }
        public bool HasCompletedTraining { get; set; }
        public int TrainingSessionsCompleted { get; set; }

        public Student()
        {
            EnrollmentDate = DateTime.Now;
            HasCompletedPreTest = false;
            HasCompletedTraining = false;
            TrainingSessionsCompleted = 0;
            UnitId = 0;
        }

        public Student(int id, string name, string rank, int unitId)
        {
            Id = id;
            Name = name;
            Rank = rank;
            UnitId = unitId;
            EnrollmentDate = DateTime.Now;
            HasCompletedPreTest = false;
            HasCompletedTraining = false;
            TrainingSessionsCompleted = 0;
        }
    }
}
