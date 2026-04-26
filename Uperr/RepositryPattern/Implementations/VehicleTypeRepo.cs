using Microsoft.EntityFrameworkCore;
using Web_Ahmed_Atef_524072_W2.Models;
using Web_Ahmed_Atef_524072_W2.RepositryPattern.Interfaces;

namespace Web_Ahmed_Atef_524072_W2.RepositryPattern.Implementations
{
    public class VehicleTypeRepo : IVehicleTypeRepo
    {
        private AppDBContext dp;
        public VehicleTypeRepo(AppDBContext dp)
        {
            this.dp = dp;
        }

        public List<VehicleType> GetAll()
        {
            return dp.VehicleTypes.Include(o => o.user).ToList();
        }
        public VehicleType GetById(int id)
        {
            return dp.VehicleTypes.Find(id);
        }
        public void Add(VehicleType vehicleType)
        {
            dp.VehicleTypes.Add(vehicleType);
            dp.SaveChanges();
        }
        public void Update(VehicleType vehicleType)
        {
            dp.VehicleTypes.Update(vehicleType);
            dp.SaveChanges();
        }
        
    }
}
