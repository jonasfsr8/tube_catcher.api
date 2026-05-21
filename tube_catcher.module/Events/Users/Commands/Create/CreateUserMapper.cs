using AutoMapper;
using tube_catcher.core.Entities;

namespace tube_catcher.module.Events.Users.Commands.Create
{
    public sealed class CreateUserMapper : Profile
    {
        public CreateUserMapper() 
        {
            CreateMap<CreateUserRequest, User>();
            CreateMap<User, CreateUserResponse>();
        }
    }
}
