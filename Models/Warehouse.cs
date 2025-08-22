using System.ComponentModel.DataAnnotations;

namespace TakealotAdminPortal.Models
{
    public class Warehouse
    {
        public int Id { get; set; }
        [Required] public string Name { get; set; } = "";
        public string? Address { get; set; }
        public ICollection<Vehicle>? Vehicles { get; set; }
        public ICollection<Vacancy>? Vacancies { get; set; }
    }
}
