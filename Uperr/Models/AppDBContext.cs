using Microsoft.EntityFrameworkCore;

namespace Web_Ahmed_Atef_524072_W2.Models
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions options) : base(options)
        {
        }

        protected AppDBContext()
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Driver> drivers { get; set; }
        public DbSet<VehicleType> VehicleTypes { get; set; }
        public DbSet<Ride> rides { get; set; }
        
    }
}
