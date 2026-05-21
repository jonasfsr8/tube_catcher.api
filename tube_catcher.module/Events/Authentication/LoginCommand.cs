using MediatR;

namespace tube_catcher.module.Events.Authentication
{
    public class LoginCommand : IRequest<JwtTokenResult>
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
