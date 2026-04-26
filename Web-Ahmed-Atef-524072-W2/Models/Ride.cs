using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web_Ahmed_Atef_524072_W2.Models
{
    public class Ride
    {
        [Key]
        public int RideId { get; set; }
        [Required]
        public string PickupLocation { get; set; }
        [Required]
        public string DropoffLocation { get; set; }
        [Range(1, int.MaxValue)]
        [Required]
        public DateTime RideDateTime { get; set; }
        public int Fare {  get; set; }
        public string Status { get; set; }
        public int DriverId { get; set; }
        [ForeignKey("DriverId")]
        public Driver driver { get; set; }
        public int ?VehicleTypeId { get; set; }
        [ForeignKey("VehicleTypeId")]
        public VehicleType? vehicleType { get; set; }
        public int? UserId { get; set; }
        [ForeignKey("UserId")]
        public User ?user { get; set; }
    }
}
