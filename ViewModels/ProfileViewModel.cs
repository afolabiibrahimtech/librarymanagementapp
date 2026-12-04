using System.ComponentModel.DataAnnotations;

namespace librarymanagementapp.ViewModels
{
    public class ProfileViewModel
    {
        public string? Email { get; set; }

        public string? Role { get; set; }

        [Display(Name = "Full Name")]
        [Required(ErrorMessage = "Please enter your full name.")]
        [StringLength(100, ErrorMessage = "Full name cannot be longer than 100 characters.")]
        public string FullName { get; set; } = "";

        [Display(Name = "Phone Number")]
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        public string? PhoneNumber { get; set; }
    }
}