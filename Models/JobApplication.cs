namespace TakealotAdminPortal.Models
{
    public class JobApplication
    {
        public int Id { get; set; }
        public int VacancyId { get; set; }
        public int UserId { get; set; }
        public string? LicenseNumber { get; set; }
        public string? ResumePath { get; set; }
        public string? Status { get; set; }

        public Vacancy? Vacancy { get; set; }
        public User? User { get; set; }
    }
}
