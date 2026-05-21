namespace tube_catcher.module.Events.Users.Commands.Delete
{
    public class DeleteUserResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTimeOffset? DateDeleted { get; set; }
    }
}
