using Riok.Mapperly.Abstractions;
using YoutubeTracker.ChannelService.Dtos;

namespace YoutubeTracker.ChannelService.Services.Mapper
{
    [Mapper]
    public partial class ChannelMapper : IWebMapper<YoutubeTracker.ChannelService.Models.Channel, ChannelDTO>
    {
        public partial ChannelDTO MapToDTO(Models.Channel model);

        public partial Models.Channel MapToResponse(ChannelDTO dto);

    }


}
