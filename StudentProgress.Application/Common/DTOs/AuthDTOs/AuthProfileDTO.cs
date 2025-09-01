using AutoMapper;
using StudentProgress.Application.Common.Mappings;
using StudentProgress.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Application.Common.DTOs.AuthDTOs
{
    public class AuthProfileDTO : IMapFrom<User>
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Role {  get; set; }
        public List<string> Permissions { get; set; }
        public void Mapping(Profile profile)
        {
            profile.CreateMap<User, AuthProfileDTO>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role))
                .ForMember(dest => dest.Permissions, opt => opt.Ignore())
                ;
        }
    }
}
