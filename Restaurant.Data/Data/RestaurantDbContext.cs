using Microsoft.EntityFrameworkCore;
using Restaurant.Data.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Data.Data
{
    public class RestaurantDbContext : DbContext
    {
        public RestaurantDbContext() { }

        public DbSet<Allergens> Allergens { get; set; }
        public DbSet<CustomerFavorites> CustomerFavorites { get; set; }
        public DbSet<CustomerOrders> CustomerOrders { get; set; }
        public DbSet<Customers> Customers { get; set; }
        public DbSet<Dish> Dish { get; set; }
        public DbSet<Employees> Employees { get; set; }
        public DbSet<Menu> Menu { get; set; }
        public DbSet<Tables> Tables { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Menu>().HasKey(e => new { e.DishId, e.AllergenId });
            modelBuilder.Entity<CustomerFavorites>().HasKey(e => new { e.CustomerId, e.DishId });
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Data Source=STUDENT13;Initial Catalog=Restaurant;Integrated Security=True;Trust Server Certificate=True",
                sqlOptions => sqlOptions.EnableRetryOnFailure()
            );
        }
    }

}
