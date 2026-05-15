using Microsoft.EntityFrameworkCore;
using Lab03_MVC_EF.Models;

namespace Lab03_MVC_EF.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Product> Products { get; set; }
    }
}
