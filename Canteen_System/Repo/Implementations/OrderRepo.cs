using Canteen_System.Data;
using Canteen_System.Models;
using Canteen_System.Repo.Interfaces;

namespace Canteen_System.Repo.Implementations
{
    public class OrderRepo : IOrderRepo
    {
        protected readonly AppDbContext db;
        public OrderRepo(AppDbContext db)
        {
            this.db = db;
        }

        public void Add(Order order)
        {
            db.Orders.Add(order);
        }

        public void Delete(int id)
        {
            var o = GetById(id);
            db.Orders.Remove(o);
        }

        public List<Order> GetAll()
        {
            var list = db.Orders.ToList();
            return list;
        }

        public Order GetById(int id)
        {
            var order = db.Orders.Find(id);
            return order;
        }

        public void Save()
        {
            db.SaveChanges();
        }

        public void Update(Order order)
        {
            db.Orders.Update(order);
        }
    }
}
