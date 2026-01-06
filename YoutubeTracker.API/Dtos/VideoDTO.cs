using YoutubeTracker.API.Models;

namespace YoutubeTracker.API.Dtos
{
    public class VideoDTO
    {
        public string? VideoUrl { get; set; }
        public string? Title { get; set; }
        public int ChannelId { get; set; }
    }
}
