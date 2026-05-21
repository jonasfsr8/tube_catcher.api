using AutoMapper;
using MediatR;
using tube_catcher.core.Exceptions;
using tube_catcher.core.Interfaces.Repositories;

namespace tube_catcher.module.Events.Users.Commands.Delete
{
    public class DeleteUserHandler : IRequestHandler<DeleteUserRequest, DeleteUserResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public DeleteUserHandler(IUnitOfWork unitOfWork, IUserRepository userRepository, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<DeleteUserResponse> Handle(DeleteUserRequest command, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetValueAsync(command.Id, cancellationToken);

            if (user is null)
            {
                throw new NotFoundException("Not found.");
            }

            _userRepository.Delete(user);

            await _unitOfWork.CommitAsync(cancellationToken);

            return _mapper.Map<DeleteUserResponse>(user);
        }
    }
}
