using System.ComponentModel.DataAnnotations;

namespace TakealotAdminPortal.Models
{
    public class Vacancy
    {
        public int Id { get; set; }
        [Required] public string Name { get; set; } = "";
        public string? Description { get; set; }
        [Required] public int WarehouseId { get; set; }
        public Warehouse? Warehouse { get; set; }
    }
}
