using AutoMapper;
using MediatR;
using tube_catcher.core.Exceptions;
using tube_catcher.core.Interfaces.Repositories;

namespace tube_catcher.module.Events.Users.Queries.Get
{
    public class GetUserHandler : IRequestHandler<GetUserRequest, GetUserResponse>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public GetUserHandler(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<GetUserResponse> Handle(GetUserRequest command, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetValueAsync(command.Id, cancellationToken);

            if (user is null)
            {
                throw new NotFoundException("Not found.");
            }

            return _mapper.Map<GetUserResponse>(user);
        }
    }
}
