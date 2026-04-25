using Canteen_System.Data;
using Canteen_System.Models;
using Canteen_System.Repo.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Canteen_System.Repo.Implementations
{
    public class FoodItemRepo : IFoodItemRepo
    {
        protected readonly AppDbContext db;
        public FoodItemRepo(AppDbContext db)
        {
            this.db = db;
        }
        public void Add(FoodItem fooditem)
        {
            db.FoodItems.Add(fooditem);
        }

        public void Delete(int id)
        {
            var f = GetById(id);
            db.FoodItems.Remove(f);
        }

        public List<FoodItem> GetAll()
        {
            var list = db.FoodItems
                .Include(x => x.User)
                .ToList();
            return list;
        }

        public List<User> GetAllAdmins()
        {
            var u = db.Users.Where(x => x.Role == "Admin").ToList();
            return u;
        }

        public FoodItem GetById(int id)
        {
            var f = db.FoodItems.Include(x => x.User).FirstOrDefault(x => x.UserId == id);
            return f;
        }

        public void Save()
        {
            db.SaveChanges();
        }

        public void Update(FoodItem fooditem)
        {
            db.FoodItems.Update(fooditem);
        }

    }
}
