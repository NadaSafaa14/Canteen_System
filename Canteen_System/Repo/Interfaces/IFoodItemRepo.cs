using Canteen_System.Models;

namespace Canteen_System.Repo.Interfaces
{
    public interface IFoodItemRepo
    {
        public List<FoodItem> GetAll();
        public FoodItem GetById(int id);
        public void Add(FoodItem fooditem);
        public void Update(FoodItem fooditem);
        public void Delete(int id);
        public void Save();
        public List<User> GetAllAdmins();
    }
}
