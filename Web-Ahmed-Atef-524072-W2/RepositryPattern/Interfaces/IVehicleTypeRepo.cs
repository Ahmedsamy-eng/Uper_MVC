using Web_Ahmed_Atef_524072_W2.Models;

namespace Web_Ahmed_Atef_524072_W2.RepositryPattern.Interfaces
{
    public interface IVehicleTypeRepo
    {
        List<VehicleType> GetAll();
        VehicleType GetById(int id);
        void Add(VehicleType vehicleType);
        void Update(VehicleType vehicleType);
        
    }
}
