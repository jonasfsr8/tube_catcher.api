using MediatR;

namespace tube_catcher.module.Events.Users.Commands.Delete
{
    public class DeleteUserRequest : IRequest<DeleteUserResponse>
    {
        public Guid Id { get; set; }
    }
}
