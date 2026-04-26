using Microsoft.EntityFrameworkCore;
using Web_Ahmed_Atef_524072_W2.Models;
using Web_Ahmed_Atef_524072_W2.RepositryPattern.Interfaces;

namespace Web_Ahmed_Atef_524072_W2.RepositryPattern.Implementations
{
    public class DriverRepo : IDriverRepo
    {
        private AppDBContext dp;
        public DriverRepo(AppDBContext dp)
        {
            this.dp = dp;
        }

        public List<Driver> GetAll()
        {
            return dp.drivers.Include(u => u.user).ToList();
        }
        public Driver GetById(int id)
        {
            return dp.drivers.Find(id);
        }
        public void Add(Driver driver)
        {
            dp.drivers.Add(driver);
            dp.SaveChanges();
        }
        
        public void Update(Driver driver)
        {
            dp.drivers.Update(driver);
            dp.SaveChanges();
        }
        
    }
}
