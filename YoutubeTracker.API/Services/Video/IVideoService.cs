using Microsoft.AspNetCore.Mvc;
using YoutubeTracker.API.Dtos;

namespace YoutubeTracker.API.Services.Video
{
    public interface IVideoService
    {
        public Task<IEnumerable<VideoDTO>> Get();
        public Task<VideoDTO> Get(int id);
        public Task<VideoDTO> Post(VideoDTO video);
    }
}
