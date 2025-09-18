using e.authapi.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace e.authapi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
    }
}