using Web_Ahmed_Atef_524072_W2.Models;

namespace Web_Ahmed_Atef_524072_W2.RepositryPattern.Interfaces
{
    public interface IRideRepo
    {
        List<Ride> GetAll();
        Ride GetById(int id);
        void Add(Ride ride);
        void Update(Ride ride);
        
    }
}
