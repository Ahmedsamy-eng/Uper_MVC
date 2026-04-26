using System.ComponentModel.DataAnnotations;

namespace Web_Ahmed_Atef_524072_W2.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        [Required]
        public string Name { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        [Range(8,int.MaxValue)]
        public string Password { get; set; }
        [StringLength(11)]
        public string Phone { get; set; }
        public string Role { get; set; }

        public List<Driver> drivers { get; set; } = new List<Driver>();
        public List<VehicleType> VehicleTypes { get; set; } = new List<VehicleType>();
        public List<Ride> rides { get; set; } = new List<Ride>();
    }
}
