namespace YoutubeTracker.VideoService.Services.Mapper
{
    public interface IWebMapper<TWebModel,TDTO>
    {
        TWebModel MapToResponse(TDTO dto);
        TDTO MapToDTO(TWebModel model);
    }
}
