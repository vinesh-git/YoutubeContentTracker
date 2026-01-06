using Microsoft.EntityFrameworkCore;
using YoutubeTracker.AuthService.Models;

namespace YoutubeTracker.AuthService.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
    }
}
