using MediatR;

namespace tube_catcher.module.Events.Users.Queries.Get
{
    public class GetUserRequest : IRequest<GetUserResponse>
    {
        public Guid Id { get; set; }
    }
}
