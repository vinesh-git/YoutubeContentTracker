namespace YoutubeTracker.API.Models
{
    public class Video
    {
        public int Id { get; set; }
        public string? VideoUrl { get; set; }
        public string? Title { get; set; }
        public bool IsWatched { get; set; } = false;
        public DateTime AddedDate { get; set; } = DateTime.Now.Date;
        public int ChannelId { get; set; }
        public Channel? Channel { get; set; }

    }
}
