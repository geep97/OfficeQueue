using System.ComponentModel.DataAnnotations;
namespace OfficeQueue.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Enter Your ID.")]
        [Display(Name = "Student ID,staff ID or admin username")]
        public string UserName { get; set; } = "";


        [Required(ErrorMessage = "Enter your password")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";
        public string? ReturnUrl { get; set; }


    }
}
