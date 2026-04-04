using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OnlineStoreIS.Data.Models;

namespace OnlineStoreIS.Data
{
    public class StoreDbContext : IdentityDbContext<StoreUser, IdentityRole, string>
    {
        public StoreDbContext(DbContextOptions<StoreDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder
                .Entity<Category>()
                .HasData(
                        new Category { Id = 1, Name = "Electronics" },
                        new Category { Id = 2, Name = "Books" },
                        new Category { Id = 3, Name = "Accessories" },
                        new Category { Id = 4, Name = "Furniture" },
                        new Category { Id = 5, Name = "Clothes" }
                        );
        }

        public virtual DbSet<Category> Categories { get; set; }

        public virtual DbSet<Product> Products { get; set; }

        public virtual DbSet<Order> Orders { get; set; }

        public virtual DbSet<ProductClient> ProductsClients { get; set; }
        public virtual DbSet<ProductOrder> ProductsOrder { get; set; }
    }
}
