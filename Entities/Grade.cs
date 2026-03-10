using System;
using System.ComponentModel.DataAnnotations;
namespace AcademyApp.Entities
{
    public class Grade
    {
        public int Id { get; set; }
        [Range(1, 12)]
        public int Value { get; set; }
        public DateTime DateAssigned { get; set; }
        public int StudentId { get; set; }
        public Student Student { get; set; }
        public int SubjectId { get; set; }
        public Subject Subject { get; set; }
    }
}