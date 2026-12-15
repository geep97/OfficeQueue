using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
namespace OfficeQueue.Models
{
    public class ApplicationUser : IdentityUser<int>
    {
        [MaxLength(50)]

        public required string FirstName { get; set; }

        [MaxLength(50)]

        public string? MiddleName { get; set; }

        [MaxLength(50)]

        public required string LastName { get; set; }


        public bool IsActive { get; set; }

        public bool MustChangePassword { get; set; } = true;

    }
}
