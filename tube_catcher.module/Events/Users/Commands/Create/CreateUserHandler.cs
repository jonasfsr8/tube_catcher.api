using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using tube_catcher.core.Exceptions;
using tube_catcher.core.Entities;
using tube_catcher.core.Interfaces.Repositories;

namespace tube_catcher.module.Events.Users.Commands.Create
{
    public class CreateUserHandler : IRequestHandler<CreateUserRequest, CreateUserResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IPasswordHasher<User> _passwordHasher;

        public CreateUserHandler(IUnitOfWork unitOfWork, IUserRepository userRepository, IMapper mapper, IPasswordHasher<User> passwordHasher)
        {
            _unitOfWork = unitOfWork;
            _userRepository = userRepository;
            _mapper = mapper;
            _passwordHasher = passwordHasher;
        }

        public async Task<CreateUserResponse> Handle(CreateUserRequest command, CancellationToken cancellationToken)
        {
            var existingUser = await _userRepository.GetByEmailAsync(command.Email, cancellationToken);

            if (existingUser is not null)
            {
                throw new ResourceAlreadyExistsException("Resource already exists");
            }

            var user = _mapper.Map<User>(command);

            var hash = _passwordHasher.HashPassword(user, command.Password);
            user.SetPasswordHash(command.Password, hash);

            _userRepository.Add(user);

            await _unitOfWork.CommitAsync(cancellationToken);

            return _mapper.Map<CreateUserResponse>(user);
        }
    }
}
