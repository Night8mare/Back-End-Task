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
    public class AuthLoginDTO : IMapFrom<User>
    {
        public string UserName { get; set; }
        public string Token { get; set; }
        public void Mapping (Profile profile)
        {
            profile.CreateMap<User, AuthLoginDTO>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
                .ForMember(dest => dest.Token, opt => opt.Ignore())
                ;
        }
    }
}
