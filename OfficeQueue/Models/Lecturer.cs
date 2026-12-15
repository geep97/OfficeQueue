using System.ComponentModel.DataAnnotations;

namespace OfficeQueue.Models
{
    public class Lecturer
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public ApplicationUser User { get; set; } = null!;


        [MaxLength(20)]

        public required string StaffNumber { get; set; }

        public int DepartmentId { get; set; }

        public Department Department { get; set; } = null!;

        [MaxLength(20)]
        public string? Title { get; set; }

        [MaxLength(100)]

        public string? Office { get; set; }


        public List<OfficeHours> OfficeHours { get; set; } = [];

        public List<Session> Sessions { get; set; } = [];
    }
}
