namespace tube_catcher.core.Entities
{
    public sealed class User : BaseEntity
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? PasswordHash { get; set; }

        public User() { }

        public User(string name, string email, string pass)
        {
            Name = name.Trim();
            Email = email.Trim().ToLowerInvariant();
            PasswordHash = pass;
        }

        public void SetPasswordHash(string pass, string hash)
        {
            if(string.IsNullOrWhiteSpace(pass))
                throw new ArgumentNullException("Password cannot be empty.");

            PasswordHash = hash;
        }
    }
}
