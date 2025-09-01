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
    public class GetStudentProgressDTOs : IMapFrom<StudentProgresses>
    {
        public int StudentId { get; set; }
        public string FullName { get; set; }
        public string Grade { get; set; }
        public string ActivityPattern { get; set; }
        public DateTime LastActivityDate {  get; set; }
        public float Progress { get; set; }
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Role { get; set; }
        public void Mapping(Profile profile)
        {
            profile.CreateMap<StudentProgresses, GetStudentProgressDTOs>()
                .ForMember(dest => dest.StudentId, opt => opt.MapFrom(src => src.StudentUserSubject.Student.Id))
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.StudentUserSubject.Student.FullName))
                .ForMember(dest => dest.Grade, opt => opt.MapFrom(src => src.StudentUserSubject.Student.Grade))
                .ForMember(dest => dest.ActivityPattern, opt => opt.MapFrom(src => src.StudentUserSubject.Student.ActivityPattern))
                .ForMember(dest => dest.LastActivityDate, opt => opt.MapFrom(src => src.LastActivityDate))
                .ForMember(dest => dest.Progress, opt => opt.MapFrom(src => src.CompletionPercentage))
                .ForMember(dest => dest.SubjectId, opt => opt.MapFrom(src => src.StudentUserSubject.Subject.Id))
                .ForMember(dest => dest.SubjectName, opt => opt.MapFrom(src => src.StudentUserSubject.Subject.SubjectName))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.StudentUserSubject.User.Id))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.StudentUserSubject.User.UserName))
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.StudentUserSubject.User.Role))
                ;
        }
    }
}
