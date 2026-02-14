using AutoMapper;
using Microsoft.AspNetCore.Identity;
using TaskManagement.API.Models;
using TaskManagement.API.Models.DTOs.Tasks;
using TaskManagement.API.Models.DTOs.Users;

namespace TaskManagement.API.Mappings
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<ATask, CreateOrUpdateTaskDto>().ReverseMap();
            CreateMap<ATask, TaskDto>().ReverseMap();

            CreateMap<IdentityUser, CreateOrUpdateUserDto>().ReverseMap();
            CreateMap<IdentityUser, UserDto>().ReverseMap();
        }
    }
}
