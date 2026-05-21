namespace tube_catcher.module.Events.Users.Commands.Update
{
    public class UpdateUserResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTimeOffset DateUpdated { get; set; }
    }
}
