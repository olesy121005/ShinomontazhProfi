using Microsoft.EntityFrameworkCore;
using ShinomontazhProfi.Models;

namespace ShinomontazhProfi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Order> Orders { get; set; }
    }
}
