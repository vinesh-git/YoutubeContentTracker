using YoutubeTracker.ChannelService.Dtos;

namespace YoutubeTracker.ChannelService.Services.Channel
{
    public interface IChannelService
    {
        public Task<IEnumerable<ChannelDTO>> Get();
        public Task<ChannelDTO> Get(int id);
        public Task<ChannelDTO> Post(YoutubeTracker.ChannelService.Models.Channel channel);
    }
}
