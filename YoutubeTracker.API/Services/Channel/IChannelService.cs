using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using YoutubeTracker.API.Dtos;

namespace YoutubeTracker.API.Services.Channel
{
    public interface IChannelService
    {
        public Task<IEnumerable<ChannelDTO>> Get();
        public Task<ChannelDTO> Get(int id);
        public Task<ChannelDTO> Post([FromBody] YoutubeTracker.API.Models.Channel channel);
    }
}
