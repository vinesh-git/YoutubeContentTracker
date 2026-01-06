using Microsoft.EntityFrameworkCore;
using YoutubeTracker.VideoService.Models;

namespace YoutubeTracker.VideoService.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Video> Videos { get; set; }
    }
}
