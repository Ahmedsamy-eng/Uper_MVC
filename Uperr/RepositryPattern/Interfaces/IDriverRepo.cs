using Web_Ahmed_Atef_524072_W2.Models;

namespace Web_Ahmed_Atef_524072_W2.RepositryPattern.Interfaces
{
    public interface IDriverRepo
    {
        List<Driver> GetAll();
        Driver GetById(int id);
        void Add(Driver driver);
        void Update(Driver driver);
        
    }
}
