using System.ComponentModel.DataAnnotations;
namespace OfficeQueue.Models
{
    public class Faculty
    {
        public int Id { get; set; }

        public int CollegeId { get; set; }

        public College College { get; set; } = null!;

        [MaxLength(100)]

        public required string Name { get; set; }

        public List<Department> Departments { get; set; } = [];


    }
}
