using Microsoft.AspNetCore.Mvc;
using YoutubeTracker.API.Dtos;

namespace YoutubeTracker.API.Services.Auth
{
    public interface IAuthService
    {
        Task RegisterUser(RegisterDTO register);
        Task<TokenDTO> Login(LoginDTO login);
    }
}
