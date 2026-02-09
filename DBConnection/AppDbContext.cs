using Microsoft.EntityFrameworkCore;
using MYWebApplication.Model;

namespace MYWebApplication.DBConnection
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Users> Users { get; set; }
        public DbSet<Products> Products { get; set; }
    }

   
}
