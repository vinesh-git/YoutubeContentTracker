using YoutubeTracker.API.Dtos;
using Riok.Mapperly.Abstractions;

namespace YoutubeTracker.API.Services.Mapper
{
    [Mapper]
    public partial class ChannelMapper : IWebMapper<YoutubeTracker.API.Models.Channel, ChannelDTO>
    {
        public partial ChannelDTO MapToDTO(Models.Channel model);

        public partial Models.Channel MapToResponse(ChannelDTO dto);
    }

    [Mapper]
    public partial class VideoMapper : IWebMapper<YoutubeTracker.API.Models.Video, VideoDTO>
    {
        public partial VideoDTO MapToDTO(Models.Video model);

        public partial Models.Video MapToResponse(VideoDTO dto);
    }


}
