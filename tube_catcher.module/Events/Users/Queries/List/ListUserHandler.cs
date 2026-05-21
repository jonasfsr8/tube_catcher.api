using AutoMapper;
using MediatR;
using tube_catcher.core.Interfaces.Repositories;

namespace tube_catcher.module.Events.Users.Queries.List
{
    public class ListUserHandler : IRequestHandler<ListUserRequest, IEnumerable<ListUserResponse>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public ListUserHandler(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ListUserResponse>> Handle(ListUserRequest command, CancellationToken cancellationToken)
        {
            var users = await _userRepository.GetValuesAsync(cancellationToken);
            return _mapper.Map<IEnumerable<ListUserResponse>>(users);
        }
    }
}
