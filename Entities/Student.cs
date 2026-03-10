using System;
using System.Collections.Generic;
namespace AcademyApp.Entities
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime BirthDate { get; set; }
        public int GroupId { get; set; }
        public Group Group { get; set; }
        public List<Grade> Grades { get; set; } = new();
    }
}
