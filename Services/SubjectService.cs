using System;
using System.Linq;
using AcademyApp.Context;
using AcademyApp.Entities;
namespace AcademyApp.Services
{
    public class SubjectService
    {
        private readonly AcademyDbContext _db;
        public SubjectService(AcademyDbContext db)
        {
            _db = db;
        }
        public void AddSubject(string name, string? description)
        {
            var subject = new Subject
            {
                Name = name,
                Description = description
            };
            _db.Subjects.Add(subject);
            _db.SaveChanges();

            Console.WriteLine("Subject added.");
        }
        public void GetAllSubjects()
        {
            var subjects = _db.Subjects.ToList();
            foreach (var s in subjects)
                Console.WriteLine($"{s.Id} {s.Name} {s.Description}");
        }
        public void GetSubjectById(int id)
        {
            var subject = _db.Subjects.Find(id);

            if (subject == null)
            {
                Console.WriteLine("Subject not found");
                return;
            }

            Console.WriteLine($"{subject.Id} {subject.Name} {subject.Description}");
        }
        public void UpdateSubject(int id, string name, string? description)
        {
            var subject = _db.Subjects.Find(id);

            if (subject == null)
            {
                Console.WriteLine("Subject not found");
                return;
            }
            subject.Name = name;
            subject.Description = description;
            _db.SaveChanges();
            Console.WriteLine("Subject updated.");
        }
        public void DeleteSubject(int id)
        {
            var subject = _db.Subjects.Find(id);
            if (subject == null)
            {
                Console.WriteLine("Subject not found");
                return;
            }
            _db.Subjects.Remove(subject);
            _db.SaveChanges();
            Console.WriteLine("Subject deleted.");
        }
    }
}