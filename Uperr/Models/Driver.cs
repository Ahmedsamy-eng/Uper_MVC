using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web_Ahmed_Atef_524072_W2.Models
{
    public class Driver
    {
        [Key]
        public int DriverId { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public int LicenceNumber { get; set; }
        [StringLength(11)]
        public string Phone {  get; set; }
        public string Status { get; set; }
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User user { get; set; }
        public List<Ride> rides { get; set; } = new List<Ride>();

    }
}
