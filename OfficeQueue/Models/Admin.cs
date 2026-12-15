using System.ComponentModel.DataAnnotations;


namespace OfficeQueue.Models
{
    public class Admin
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public ApplicationUser User { get; set; } = null!;


        public int? CollegeId { get; set; }

        public College? College { get; set; }

        public int? FacultyId { get; set; }

        public Faculty? Faculty { get; set; }
    }
}
