using AutoMapper;
using StudentProgress.Application.Common.Mappings;
using StudentProgress.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Application.Common.DTOs.Users
{
    public class StudentTeacherDTO : IMapFrom<StudentUserSubject>
    {
        public int StudentId { get; set; }
        public string FullName { get; set; }
        public string TeacherName { get; set; }
        public void Mapping(Profile profile)
        {
            profile.CreateMap<StudentUserSubject, StudentTeacherDTO>()
                .ForMember(dest => dest.StudentId, opt => opt.MapFrom(src => src.StudentId))
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.Student.FullName))
                .ForMember(dest => dest.TeacherName, opt => opt.MapFrom(src => src.User.UserName));
        }
    }
}
