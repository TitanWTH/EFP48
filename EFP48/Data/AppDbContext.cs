using Microsoft.EntityFrameworkCore;
using EFP48.Data.Entity;

namespace EFP48.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\mssqllocaldb;Database=EFP48Db;Trusted_Connection=True;");
        }
    }
}