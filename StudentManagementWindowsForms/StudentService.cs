using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentManagementWindowsForms
{
    public class StudentService
    {
        private List<Student> students = new List<Student>();
        private List<Grade> grades = new List<Grade>();
        private int nextStudentId = 1;
        private int nextGradeId = 1;

        public StudentService()
        {
            InitializeTestData();
        }

        private void InitializeTestData()
        {
            AddStudent("Иван", "Иванов", "ИТ-101");
            AddStudent("Петр", "Петров", "ИТ-101");
            AddStudent("Мария", "Сидорова", "ИТ-102");
            AddStudent("Анна", "Кузнецова", "ИТ-102");

            AddGrade(1, "Математика", 5);
            AddGrade(1, "Физика", 4);
            AddGrade(2, "Математика", 3);
            AddGrade(3, "Программирование", 5);
            AddGrade(4, "Базы данных", 4);
        }

        public void AddStudent(string firstName, string lastName, string group)
        {
            var student = new Student
            {
                Id = nextStudentId++,
                FirstName = firstName,
                LastName = lastName,
                Group = group,
                EnrollmentDate = DateTime.Now,
                IsActive = true
            };
            students.Add(student);
        }

        public void AddGrade(int studentId, string subject, int grade)
        {
            var student = students.FirstOrDefault(s => s.Id == studentId);
            if (student != null)
            {
                if (!student.Grades.ContainsKey(subject))
                {
                    student.Grades[subject] = new List<int>();
                }
                student.Grades[subject].Add(grade);
                grades.Add(new Grade
                {
                    Id = nextGradeId++,
                    StudentId = studentId,
                    Subject = subject,
                    Value = grade,
                    Date = DateTime.Now
                });
            }
        }

        public void ExpelStudent(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student != null)
            {
                student.IsActive = false;
            }
        }

        public List<Student> GetAllStudents() => students;
        public List<Student> GetActiveStudents() => students.Where(s => s.IsActive).ToList();
        public Student GetStudentById(int id) => students.FirstOrDefault(s => s.Id == id);
    }

    public class Grade
    {
        public int Id { get; set; }
        public string Subject { get; set; }
        public int Value { get; set; }
        public DateTime Date { get; set; }
        public int StudentId { get; set; }
    }
}