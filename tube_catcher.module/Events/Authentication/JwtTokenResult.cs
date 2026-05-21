namespace tube_catcher.module.Events.Authentication
{
    public class JwtTokenResult
    {
        public string Token { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
