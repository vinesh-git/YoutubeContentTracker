using YoutubeTracker.AuthService.Models;

namespace YoutubeTracker.AuthService.Services.Auth
{
    public interface ITokenGenerator
    {
        string GenerateToken(User user);
    }
}
