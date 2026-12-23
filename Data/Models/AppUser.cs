using Microsoft.AspNetCore.Identity;

namespace UserManager.Data.Models
{
    public class AppUser : IdentityUser
    {
        public required string FirstName { get; set; }
        public string? LastName { get; set; }

        public bool IsBlocked { get; set; }

        public DateTime? LastLoginTime { get; set; }
        public DateTime RegistrationTime { get; set; } = DateTime.UtcNow;


        public string? Occupation { get; set; }
        public string? Company { get; set; }
    }
}
