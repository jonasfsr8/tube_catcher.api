using MediatR;

namespace tube_catcher.module.Events.Users.Queries.List
{
    public class ListUserRequest : IRequest<IEnumerable<ListUserResponse>>;
}
