using System.ComponentModel.DataAnnotations;
namespace OfficeQueue.Models
{
    public class Department
    {
        public int Id { get; set; }

        public int FacultyId { get; set; }

        public Faculty Faculty { get; set; } = null!;

        [MaxLength(100)]
        public required string Name { get; set; }

        public List<ProgrammeStream> ProgrammeStream { get; set; } = [];
        public List<Lecturer> Lecturers { get; set; } = [];

    }
}
