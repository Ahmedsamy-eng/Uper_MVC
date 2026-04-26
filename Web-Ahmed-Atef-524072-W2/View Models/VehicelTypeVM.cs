using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using Web_Ahmed_Atef_524072_W2.Models;

namespace Web_Ahmed_Atef_524072_W2.View_Models
{
    public class VehicelTypeVM
    {
        public int VehicleTypeId { get; set; }
        [Required]
        public string Name { get; set; }
        [Range(1, int.MaxValue)]
        public int BaseFare { get; set; }
        public string UserName { get; set; }
        public int UserId { get; set; }
        public User user { get; set; }
        public List<Ride> rides { get; set; } = new List<Ride>();

        public List<SelectListItem> userss { get; set; }

    }
}
