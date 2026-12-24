namespace UserManager.Data.Models
{
    public class AppUserViewModel
    {
        public required string Id { get; set; }
        public required string FullName { get; set; }
        public required string Email { get; set; }
        public string? Details { get; set; }
        public required string Status { get; set; }
        public DateTime? LastLoginTime { get; set; }
        public DateTime RegistrationTime { get; set; }

    }
}
