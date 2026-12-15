using System.ComponentModel.DataAnnotations;
namespace OfficeQueue.Models
{
    public class ProgrammeStream
    {
        public int Id { get; set; }
        public int ProgrammeId { get; set; }

        public Programme Programme { get; set; } = null!;

        [MaxLength(100)]
        public required string Name { get; set; }

        [MaxLength(50)]

        public string? StreamCode { get; set; }

        public int DepartmentId { get; set; }

        public Department Department { get; set; } = null!;

        public bool IsActive { get; set; }


        public List<Student> Students { get; set; } = [];
    }
}
