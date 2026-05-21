namespace tube_catcher.module.Events.Users.Commands.Create
{
    public class CreateUserResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTimeOffset DateCreated { get; set; }
    }
}
