using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YoutubeTracker.API.Data;
using YoutubeTracker.API.Dtos;
using YoutubeTracker.API.Models;

namespace YoutubeTracker.API.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly ITokenGenerator _GenerateToken;
        public AuthService(ApplicationDbContext context, ITokenGenerator generateToken)
        {
            _context = context;
            _GenerateToken = generateToken;
        }
        public async Task<TokenDTO> Login(LoginDTO login)
        {
            var user = await _context.Users.FirstOrDefaultAsync(user => user.Email == login.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(login.Password, user.PasswordHash))
                throw new UnauthorizedAccessException("Invalid Credentials");
            var token = _GenerateToken.GenerateToken(user);
            return new TokenDTO
            {
                Token = token,
                ExpiresAt = DateTime.Now.AddMinutes(60),
            };
        }

        public async Task RegisterUser(RegisterDTO register)
        {
            if (_context.Users.Any(u => u.Email == register.Email))
                throw new Exception("Invalid User");
            var hashed = BCrypt.Net.BCrypt.HashPassword(register.Password);
            var regObj = new User
            {
                Email = register.Email,
                PasswordHash = hashed
            };
            _context.Users.Add(regObj);
            await _context.SaveChangesAsync();
        }
    }
}
