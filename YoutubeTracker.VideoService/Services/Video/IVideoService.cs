using YoutubeTracker.VideoService.Dtos;

namespace YoutubeTracker.VideoService.Services.Video
{
    public interface IVideoService
    {
        public Task<IEnumerable<VideoDTO>> Get();
        public Task<VideoDTO> Get(int id);
        public Task<VideoDTO> Post(VideoDTO video);
    }
}
