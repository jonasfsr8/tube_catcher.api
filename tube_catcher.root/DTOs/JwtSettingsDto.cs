namespace tube_catcher.root.DTOs
{
    public class JwtSettingsDto
    {
        public string Key { get; set; }
        public string Issuer { get; set; }
        public string Audience { get; set; }
        public int ExpireHours { get; set; }
    }
}
