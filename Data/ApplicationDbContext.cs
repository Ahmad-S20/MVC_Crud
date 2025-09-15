using e_commerce.Models;
using Microsoft.EntityFrameworkCore;

namespace e_commerce.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Category> Categories { set; get; }
        public DbSet<Product> products { set; get; }

        public DbSet<Company> companies { set; get; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
 
            optionsBuilder.UseSqlServer("Server=.;Database=AhShop;Trusted_Connection=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Category>().HasData(
                new Category { id = 1,name = "Moviles"},
                new Category { id = 2, name = "IPads" },
                new Category { id = 3, name = "Laptops" },
                new Category { id = 4, name = "PCs" },
                new Category { id = 5, name = "Cameras" }
                );
        }
    }
}
