using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web_Ahmed_Atef_524072_W2.Models
{
    public class VehicleType
    {
        [Key]
        public int VehicleTypeId { get; set; }
        [Required]
        public string Name { get; set; }
        [Range(1, int.MaxValue)]
        public int BaseFare { get; set; }
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User user { get; set; }
        public List<Ride> rides { get; set; } = new List<Ride>();

    }
}
