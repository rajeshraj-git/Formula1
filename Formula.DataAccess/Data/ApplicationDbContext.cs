using Formula.Models.Models;
using Microsoft.EntityFrameworkCore;
using project_001.Models;

namespace project_001.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options)
        {
            
        }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category() { Name = "Action", Id = 1, DisplayOrder = 1 },
                new Category() { Name = "Comedy", Id = 2, DisplayOrder = 3 },
                new Category() { Name = "Horror", Id = 3, DisplayOrder = 2 },
                new Category() { Name = "Romantic", Id = 4, DisplayOrder = 4 });

            modelBuilder.Entity<Product>().HasData(
                new Product()
                {
                    Id= 1,
                    Title = "Game of thrones",
                    Description = "An Ancient war between seven kingdoms to fight for Iron throne",
                    Author = "St.Lewis",
                    Price = 100,
                    CategoryId = 2
                },
                new Product()
                {
                    Id = 2,
                    Title = "Mind Games",
                    Description = "particepents joins in a games plays life and death situations",
                    Author = "Tim",
                    Price = 120,
                    CategoryId = 3
                });
        }
    }
}
