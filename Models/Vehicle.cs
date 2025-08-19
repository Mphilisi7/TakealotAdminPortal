using System.ComponentModel.DataAnnotations;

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
    }
}
