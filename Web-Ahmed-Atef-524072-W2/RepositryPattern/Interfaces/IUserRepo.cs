using Web_Ahmed_Atef_524072_W2.Models;

namespace Web_Ahmed_Atef_524072_W2.RepositryPattern.Interfaces
{
    public interface IUserRepo
    {
        List<User> Search(string ?search);
        List<User> GetAll();
        User GetById(int id);
        void Add(User user);
        void Update(User user);
        void Delete(int id);
    }
}
