using AutoMapper;
using MediatR;
using tube_catcher.core.Exceptions;
using tube_catcher.core.Interfaces.Repositories;

namespace tube_catcher.module.Events.Users.Commands.Update
{
    public class UpdateUserHandler : IRequestHandler<UpdateUserRequest, UpdateUserResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public UpdateUserHandler(IUnitOfWork unitOfWork, IUserRepository userRepository, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<UpdateUserResponse> Handle(UpdateUserRequest command, CancellationToken cancellationToken)
        {
            var existingUser = await _userRepository.GetValueAsync(command.Id, cancellationToken);

            if (existingUser is null)
            {
                throw new NotFoundException("Not found.");
            }

            var userWithSameEmail = await _userRepository.GetByEmailAsync(command.Email, cancellationToken);

            if (userWithSameEmail != null && userWithSameEmail.Id != command.Id)
            {
                throw new Exception("Email already in use.");
            }

            _mapper.Map(command, existingUser);

            _userRepository.Update(existingUser);

            await _unitOfWork.CommitAsync(cancellationToken);

            return _mapper.Map<UpdateUserResponse>(existingUser);
        }
    }
}
