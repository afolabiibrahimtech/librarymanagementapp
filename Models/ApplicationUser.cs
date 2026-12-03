using Microsoft.AspNetCore.Identity;

namespace librarymanagementapp.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = "";
    }
}