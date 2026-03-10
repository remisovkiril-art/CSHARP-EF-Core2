using System.Collections.Generic;
namespace AcademyApp.Entities
{
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Curator Curator { get; set; }
        public List<Student> Students { get; set; } = new();
    }
}
