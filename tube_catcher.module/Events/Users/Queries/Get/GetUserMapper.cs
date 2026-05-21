using AutoMapper;
using tube_catcher.core.Entities;

namespace tube_catcher.module.Events.Users.Queries.Get
{
    public sealed class GetUserMapper : Profile
    {
        public GetUserMapper() 
        {
            CreateMap<User, GetUserResponse>();
        }
    }
}
