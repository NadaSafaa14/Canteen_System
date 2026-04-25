using Canteen_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Canteen_System.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Staff> Staffs { get; set; }
        public DbSet<FoodItem> FoodItems { get; set; }
        public DbSet<Order> Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasMany(u => u.Staffs)
                .WithOne(u => u.User)
                .HasForeignKey(u => u.UserId);

            modelBuilder.Entity<User>()
                .HasMany(o => o.orders)
                .WithOne(o =>  o.User)      
                .HasForeignKey(o => o.UserId);

            modelBuilder.Entity<User>()
                .HasMany(f => f.FoodItems)
                .WithOne(f => f.User)
                .HasForeignKey(f => f.UserId);

            modelBuilder.Entity<Staff>()
                .HasMany(s => s.Orders)
                .WithOne(s => s.Staff)
                .HasForeignKey(s => s.StaffId);

            modelBuilder.Entity<FoodItem>()
                .HasMany(f => f.Orders)
                .WithOne(f => f.FoodItem)
                .HasForeignKey(f => f.FoodItemId);
        }
    }
}
