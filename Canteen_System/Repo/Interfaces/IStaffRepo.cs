using Canteen_System.Models;

namespace Canteen_System.Repo.Interfaces
{
    public interface IStaffRepo
    {
        public List<Staff> GetAll();
        public Staff GetById(int id);
        public void Add(Staff staff);
        public void Update(Staff staff);
        public void Delete(int id);
        public void Save();
        public List<User> GetAllAdmins();
    }
}
