namespace YoutubeTracker.AuthService.Dtos
{
    public class TokenDTO
    {
        public string? Token { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
