using System;
using System.Linq;
using AcademyApp.Context;
using AcademyApp.Entities;
namespace AcademyApp.Services
{
    public class GradeService
    {
        private readonly AcademyDbContext _db;
        public GradeService(AcademyDbContext db)
        {
            _db = db;
        }
        public void AddGrade(int studentId, int subjectId, int value)
        {
            if (value < 1 || value > 12)
            {
                Console.WriteLine("Grade must be between 1 and 12");
                return;
            }
            var student = _db.Students.Find(studentId);
            var subject = _db.Subjects.Find(subjectId);
            if (student == null || subject == null)
            {
                Console.WriteLine("Student or Subject not found");
                return;
            }
            var grade = new Grade
            {
                StudentId = studentId,
                SubjectId = subjectId,
                Value = value,
                DateAssigned = DateTime.Now
            };
            _db.Grades.Add(grade);
            _db.SaveChanges();
            Console.WriteLine("Grade added.");
        }
        public void GetGradesForStudent(int studentId)
        {
            var grades = _db.Grades
                .Where(g => g.StudentId == studentId)
                .ToList();

            foreach (var g in grades)
                Console.WriteLine($"{g.Id} {g.Value} {g.DateAssigned}");
        }
        public void GetGradesForSubject(int subjectId)
        {
            var grades = _db.Grades
                .Where(g => g.SubjectId == subjectId)
                .ToList();

            foreach (var g in grades)
                Console.WriteLine($"{g.Id} {g.Value} {g.DateAssigned}");
        }
        public void UpdateGrade(int gradeId, int newValue)
        {
            var grade = _db.Grades.Find(gradeId);
            if (grade == null)
            {
                Console.WriteLine("Grade not found");
                return;
            }
            if (newValue < 1 || newValue > 12)
            {
                Console.WriteLine("Grade must be between 1 and 12");
                return;
            }
            grade.Value = newValue;
            _db.SaveChanges();
            Console.WriteLine("Grade updated.");
        }
        public void DeleteGrade(int gradeId)
        {
            var grade = _db.Grades.Find(gradeId);
            if (grade == null)
            {
                Console.WriteLine("Grade not found");
                return;
            }
            _db.Grades.Remove(grade);
            _db.SaveChanges();
            Console.WriteLine("Grade deleted.");
        }
    }
}