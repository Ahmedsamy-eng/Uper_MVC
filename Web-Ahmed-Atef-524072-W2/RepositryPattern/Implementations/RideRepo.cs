using Microsoft.EntityFrameworkCore;
using Web_Ahmed_Atef_524072_W2.Models;
using Web_Ahmed_Atef_524072_W2.RepositryPattern.Interfaces;

namespace Web_Ahmed_Atef_524072_W2.RepositryPattern.Implementations
{
    public class RideRepo : IRideRepo
    {
        private AppDBContext dp;
        public RideRepo(AppDBContext dp)
        {
            this.dp = dp;
        }

        public List<Ride> GetAll()
        {
            return dp.rides
                .Include(o => o.user)
                .Include(d => d.driver)
                .Include(v => v.vehicleType)
                .ToList();
        }
        public Ride GetById(int id)
        {
            return dp.rides.Include(o => o.user)
                .Include(d => d.driver)
                .Include(v => v.vehicleType)
                .FirstOrDefault(o => o.RideId == id);
        }
        public void Add(Ride ride)
        {
            dp.rides.Add(ride);
            dp.SaveChanges();
        }
        public void Update(Ride ride)
        {
            dp.rides.Update(ride);
            dp.SaveChanges();
        }
        
    }
}
