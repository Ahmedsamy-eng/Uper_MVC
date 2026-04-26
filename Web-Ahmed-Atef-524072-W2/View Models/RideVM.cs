using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Web_Ahmed_Atef_524072_W2.Models;

namespace Web_Ahmed_Atef_524072_W2.View_Models
{
    public class RideVM
    {
        [Key]
        public int RideId { get; set; }
        [Required]
        public string PickupLocation { get; set; }
        [Required]
        public string DropoffLocation { get; set; }
        [Range(1, int.MaxValue)]
        public int Fare { get; set; }
        public string Status { get; set; }
        public string? DriverName { get; set; }
        public DateTime RideDateTime { get; set; }
        public int? DriverId { get; set; }
        [ForeignKey("DriverId")]
        public Driver? driver { get; set; }
        public string VehicleTypeIdName { get; set; }
        public int? VehicleTypeId { get; set; }
        [ForeignKey("VehicleTypeId")]
        public VehicleType? vehicleType { get; set; }
        public string? UserName { get; set; }
        public int? UserId { get; set; }
        [ForeignKey("UserId")]
        public User? user { get; set; }
        public List<SelectListItem> users { get; set; }
        public List<SelectListItem> drivers { get; set; }
        public List<SelectListItem> vehicels { get; set; }

    }
}
