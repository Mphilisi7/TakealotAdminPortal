using System.ComponentModel.DataAnnotations;

namespace TakealotAdminPortal.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required] public string FirstName { get; set; } = "";
        [Required] public string LastName { get; set; } = "";
        [Required, EmailAddress] public string Email { get; set; } = "";
        public string? ContactNumber { get; set; }
        public string? Address { get; set; }
        [Required] public string PasswordHash { get; set; } = "";
        [Required] public string Role { get; set; } = "Admin"; // Admin/Driver
    }
}
