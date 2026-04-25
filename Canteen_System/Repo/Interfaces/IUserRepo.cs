using Canteen_System.Models;

namespace Canteen_System.Repo.Interfaces
{
    public interface IUserRepo
    {
        public List<User> GetAll();
        public User GetById(int id);
        public void Add(User user);
        public void Update(User user);
        public void Delete(int id);
        public void Save();
    }
}
