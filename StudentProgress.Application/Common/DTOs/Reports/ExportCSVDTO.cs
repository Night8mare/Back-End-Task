using AutoMapper;
using StudentProgress.Application.Common.Mappings;
using StudentProgress.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Application.Common.DTOs.Reports
{
    public class ExportCSVDTO : IMapFrom<StudentProgresses>
    {
        public string StudentName { get; set; }
        public Grade Grade { get; set; }
        public string Subject { get; set; }
        public float CompletionPercentage { get; set; }
        public float AssessmentScore { get; set; }
        public DateTime LastActivity { get; set; }

        public void Mapping(Profile profile)
        {
            profile.CreateMap<StudentProgresses, ExportCSVDTO>()
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.StudentUserSubject.Student.FullName))
                .ForMember(dest => dest.Grade, opt => opt.MapFrom(src => src.StudentUserSubject.Student.Grade))
                .ForMember(dest => dest.Subject, opt => opt.MapFrom(src => src.StudentUserSubject.Subject.SubjectName))
                .ForMember(dest => dest.CompletionPercentage, opt => opt.MapFrom(src => src.CompletionPercentage))
                .ForMember(dest => dest.AssessmentScore, opt => opt.MapFrom(src => src.AssessmentScore))
                .ForMember(dest => dest.LastActivity, opt => opt.MapFrom(src => src.LastActivityDate));
        }
    }
}
