using tube_catcher.core.Entities;
using tube_catcher.module.Events.Authentication;

namespace tube_catcher.module.Interfaces
{
    public interface IJwtService
    {
        JwtTokenResult GeneretToke(User user);
    }
}