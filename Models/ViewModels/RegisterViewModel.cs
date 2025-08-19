using System.ComponentModel.DataAnnotations;

namespace TakealotAdminPortal.Models.ViewModels
{
    public class RegisterViewModel
    {
        [Required] public string FirstName { get; set; } = "";
        [Required] public string LastName { get; set; } = "";
        [Required, EmailAddress] public string Email { get; set; } = "";
        public string? ContactNumber { get; set; }
        public string? Address { get; set; }
        [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
        [Compare("Password"), DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = "";
    }
}

