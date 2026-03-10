using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace AcademyApp.Entities
{
    public class Subject
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        public string? Description { get; set; }
        public List<Grade> Grades { get; set; } = new();
    }
}