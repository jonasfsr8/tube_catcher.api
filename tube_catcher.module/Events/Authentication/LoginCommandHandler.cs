using MediatR;
using Microsoft.AspNetCore.Identity;
using tube_catcher.core.Entities;
using tube_catcher.core.Exceptions;
using tube_catcher.core.Interfaces.Repositories;
using tube_catcher.module.Interfaces;

namespace tube_catcher.module.Events.Authentication
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, JwtTokenResult>
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;
        private readonly IPasswordHasher<User> _passwordHasher;

        public LoginCommandHandler(IUserRepository userRepository, IJwtService jwtService, IPasswordHasher<User> passwordHasher)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
            _passwordHasher = passwordHasher;
        }

        public async Task<JwtTokenResult> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);

            if (user is null)
                throw new NotFoundException("Not found.");

            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);

            if (result == PasswordVerificationResult.Failed)
                throw new UnauthorizedAccessException("Invalid username or password.");

            return _jwtService.GeneretToke(user);
        }
    }
}
