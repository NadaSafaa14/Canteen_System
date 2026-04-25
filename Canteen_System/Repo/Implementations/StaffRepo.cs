using Canteen_System.Data;
using Canteen_System.Models;
using Canteen_System.Repo.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Canteen_System.Repo.Implementations
{
    public class StaffRepo : IStaffRepo
    {
        protected readonly AppDbContext db;
        public StaffRepo(AppDbContext db)
        {
            this.db = db;
        }
        public void Add(Staff staff)
        {
            db.Staffs.Add(staff);
        }

        public void Delete(int id)
        {
            var s = GetById(id);
            db.Staffs.Remove(s);
        }

        public List<Staff> GetAll()
        {
            var ss = db.Staffs
                .Include(x => x.User)
                .ToList();
            return ss;
        }

        public List<User> GetAllAdmins()
        {
            var u = db.Users.Where(x => x.Role == "Admin").ToList();
            return u;
        }

        public Staff GetById(int id)
        {
            var s = db.Staffs.Include(a => a.User).FirstOrDefault(x => x.StaffId == id);
            return s;
        }

        public void Save()
        {
            db.SaveChanges();
        }

        public void Update(Staff staff)
        {
            db.Staffs.Update(staff);
        }
    }
}
