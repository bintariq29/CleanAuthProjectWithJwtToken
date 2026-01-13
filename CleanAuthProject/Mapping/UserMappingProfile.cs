using AutoMapper;
using CleanAuthProject.DTO;
using CleanAuthProject.Entities;
using Microsoft.AspNetCore.Identity;

namespace CleanAuthProject.Mapping
{
    public class UserMappingProfile:Profile
    {
        public UserMappingProfile()
        {
            CreateMap<CreateUserDto, User>()
    .ForMember(dest => dest.PasswordHash, opt => opt.MapFrom(src => src.Password));
            CreateMap<User, GetUserDto>();
            
        }
    }
}
