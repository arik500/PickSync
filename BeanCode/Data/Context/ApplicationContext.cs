using BeanCode.Core.Entity;
using BeanCode.Core.Enums;
using BeanCode.Core.Services;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace BeanCode.Data.Context
{
    public class ApplicationContext : DbContext
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<WarehousePart> Warehouse => Set<WarehousePart>();
        public DbSet<Organization> Organizations => Set<Organization>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<ProductMovement> ProductMovements => Set<ProductMovement>();
        public DbSet<ProductMovementPart> ProductMovementParts => Set<ProductMovementPart>();
        public DbSet<OrderPart> OrderParts => Set<OrderPart>();
        public DbSet<Order> Orders => Set<Order>();

        public ApplicationContext()
        {
            Database.EnsureCreated();
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=database.db");
        }
    }
}
