using Riok.Mapperly.Abstractions;
using YoutubeTracker.VideoService.Dtos;

namespace YoutubeTracker.VideoService.Services.Mapper
{

    [Mapper]
    public partial class VideoMapper : IWebMapper<YoutubeTracker.VideoService.Models.Video, VideoDTO>
    {
        public partial VideoDTO MapToDTO(Models.Video model);

        public partial Models.Video MapToResponse(VideoDTO dto);
    }


}
