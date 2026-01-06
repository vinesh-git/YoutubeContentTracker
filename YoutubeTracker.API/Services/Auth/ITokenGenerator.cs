using YoutubeTracker.API.Models;

namespace YoutubeTracker.API.Services.Auth
{
    public interface ITokenGenerator
    {
        string GenerateToken(User user);
    }
}
