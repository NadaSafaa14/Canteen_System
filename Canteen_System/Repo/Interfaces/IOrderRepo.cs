using Canteen_System.Models;

namespace Canteen_System.Repo.Interfaces
{
    public interface IOrderRepo
    {
        public List<Order> GetAll();
        public Order GetById(int id);
        public void Add(Order order);
        public void Update(Order order);
        public void Delete(int id);
        public void Save();
    }
}
