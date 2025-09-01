using AutoMapper;
using StudentProgress.Application.Common.Mappings;
using StudentProgress.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Application.Common.DTOs.StudentDTOs
{
    public class GetStudentDTO : IMapFrom<Student>
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string Grade {  get; set; }
        public string ActivityPattern { get; set; }
        public void Mapping (Profile profile)
        {
            profile.CreateMap<Student, GetStudentDTO>()
                .ForMember(dest => dest.StudentId,opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.FullName))
                .ForMember(dest => dest.Grade, opt => opt.MapFrom(src => src.ActivityPattern))
                ;
        }
    }
}
