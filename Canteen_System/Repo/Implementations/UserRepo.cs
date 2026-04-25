using Canteen_System.Data;
using Canteen_System.Models;
using Canteen_System.Repo.Interfaces;

namespace Canteen_System.Repo.Implementations
{
    public class UserRepo : IUserRepo
    {
        protected readonly AppDbContext db;
        public UserRepo(AppDbContext db)
        {
            this.db = db;
        }
        public void Add(User user)
        {
            db.Users.Add(user);
        }

        public void Delete(int id)
        {
            var user = GetById(id);
            db.Users.Remove(user);
        }

        public List<User> GetAll()
        {
            var users = db.Users.ToList();
            return users;
        }

        public User GetById(int id)
        {
            var user = db.Users.Find(id);
            return user;
        }

        public void Save()
        {
            db.SaveChanges();   
        }

        public void Update(User user)
        {
            db.Users.Update(user);
        }
    }
}
