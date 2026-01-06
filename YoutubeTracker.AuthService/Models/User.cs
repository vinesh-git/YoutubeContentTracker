namespace YoutubeTracker.AuthService.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; } = String.Empty;
        public string PasswordHash { get; set; } = String.Empty;
        public string role { get; set; } = "User";
    }
}
