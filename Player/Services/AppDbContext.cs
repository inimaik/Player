using Microsoft.EntityFrameworkCore;
using Player.Models;

namespace Player.Migrations
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<PlayerDetail> Players { get; set; }
    }
}
