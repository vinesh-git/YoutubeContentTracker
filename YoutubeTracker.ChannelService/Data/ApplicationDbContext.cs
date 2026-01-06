using Microsoft.EntityFrameworkCore;
using YoutubeTracker.ChannelService.Models;

namespace YoutubeTracker.ChannelService.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Channel> Channels { get; set; }
    }
}
