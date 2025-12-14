using Microsoft.EntityFrameworkCore;
using Products.Models;

namespace Products.DataAccess
{
    public class ProductsContext : DbContext
    {
        public ProductsContext(DbContextOptions<ProductsContext> contextOptions)
            : base(contextOptions)
        { }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Apple", Price = 10 },
                new Product { Id = 2, Name = "Banana", Price = 8 },
                new Product { Id = 3, Name = "Orange", Price = 12 },
                new Product { Id = 4, Name = "Milk", Price = 25 },
                new Product { Id = 5, Name = "Bread", Price = 15 }
            );
        }
    }
}
