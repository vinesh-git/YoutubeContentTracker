using YoutubeTracker.AuthService.Dtos;

namespace YoutubeTracker.AuthService.Services.Auth
{
    public interface IAuthService
    {
        Task RegisterUser(RegisterDTO register);
        Task<TokenDTO> Login(LoginDTO login);
    }
}
