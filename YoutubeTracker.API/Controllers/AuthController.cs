using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using YoutubeTracker.API.Data;
using YoutubeTracker.API.Dtos;
using YoutubeTracker.API.Models;
using YoutubeTracker.API.Services.Auth;

namespace YoutubeTracker.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authservice)
        {
            _authService = authservice;
        }

        [HttpPost("RegisterUser")]
        public async Task<IActionResult> RegisterUser([FromBody] RegisterDTO register)
        {
            await _authService.RegisterUser(register);
            return Ok("User registered");
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO login)
        {
            var response = await _authService.Login(login);
            return Ok(response);
        }

    }
}
