using AutoMapper;
using tube_catcher.core.Entities;

namespace tube_catcher.module.Events.Users.Commands.Update
{
    public sealed class UpdateUserMapper : Profile
    {
        public UpdateUserMapper() 
        {
            CreateMap<UpdateUserRequest, User>();
            CreateMap<User, UpdateUserResponse>();
        }
    }
}
