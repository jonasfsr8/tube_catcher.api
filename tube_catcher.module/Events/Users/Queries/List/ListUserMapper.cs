using AutoMapper;
using tube_catcher.core.Entities;

namespace tube_catcher.module.Events.Users.Queries.List
{
    public sealed class ListUserMapper : Profile
    {
        public ListUserMapper() 
        {
            CreateMap<User, ListUserResponse>();
        }
    }
}
