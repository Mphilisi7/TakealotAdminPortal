using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TakealotAdminPortal.Models
{
    public class Vehicle
    {
        public int Id { get; set; }
        public string? Make { get; set; }
        public string? Model { get; set; }
        [Required] public string LicensePlate { get; set; } = "";
        public string? VehicleImagePath { get; set; }

        [Required] public int WarehouseId { get; set; }
        public Warehouse? Warehouse { get; set; }

        // Add this for file uploads (not mapped to database)
        [NotMapped]
        public IFormFile? ImageFile { get; set; }
    }
}