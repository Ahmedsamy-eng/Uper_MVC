using Web_Ahmed_Atef_524072_W2.Models;
using Web_Ahmed_Atef_524072_W2.RepositryPattern.Interfaces;

namespace Web_Ahmed_Atef_524072_W2.RepositryPattern.Implementations
{
    public class UserRepo : IUserRepo
    {
        private AppDBContext dp;
        public UserRepo(AppDBContext dp)
        {
            this.dp = dp;
        }

        public List<User> Search(string? search)
        {
            return dp.Users.ToList();
        }
        public List<User> GetAll()
        {
            return dp.Users.ToList();
        }
        public User GetById(int id)
        {
            return dp.Users.Find(id);
        }
        public void Add(User user)
        {
            dp.Users.Add(user);
            dp.SaveChanges();
        }
        public void Update(User user)
        {
            dp.Users.Update(user);
            dp.SaveChanges();
        }
        public void Delete(int id)
        {
            var u = GetById(id);
            if (u != null)
            {
                dp.Users.Remove(u);
                dp.SaveChanges();
            }
        }
    }
}
