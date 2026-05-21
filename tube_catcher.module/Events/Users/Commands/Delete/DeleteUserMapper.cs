using AutoMapper;
using tube_catcher.core.Entities;

namespace tube_catcher.module.Events.Users.Commands.Delete
{
    public sealed class DeleteUserMapper : Profile
    {
        public DeleteUserMapper()
        {
            CreateMap<User, DeleteUserResponse>();
        }
    }
}
