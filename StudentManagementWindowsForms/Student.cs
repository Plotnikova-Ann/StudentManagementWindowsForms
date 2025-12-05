using System;
using System.Collections.Generic;

namespace StudentManagementWindowsForms
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Group { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public bool IsActive { get; set; } = true;
        public Dictionary<string, List<int>> Grades { get; set; } = new Dictionary<string, List<int>>();

        public double GetAverageGrade()
        {
            if (Grades.Count == 0) return 0;

            double sum = 0;
            int count = 0;
            foreach (var subject in Grades)
            {
                foreach (var grade in subject.Value)
                {
                    sum += grade;
                    count++;
                }
            }
            return count > 0 ? Math.Round(sum / count, 2) : 0;
        }

        public string FullName => $"{LastName} {FirstName}";
        public string Status => IsActive ? "Активен" : "Отчислен";
    }
}