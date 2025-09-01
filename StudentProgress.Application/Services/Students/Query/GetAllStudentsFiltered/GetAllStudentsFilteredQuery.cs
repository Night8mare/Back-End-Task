using AutoMapper;
using MediatR;
using StudentProgress.Application.Common.DTOs.StudentDTOs;
using StudentProgress.Application.Common.Exceptions;
using StudentProgress.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Application.Services.Students.Query.GetAllStudentsFiltered
{
    public class GetAllStudentsFilteredQuery : IRequest<MetaResult<IEnumerable<GetStudentProgressDTOs>>>
    {
        public Grade? Grade { get; set; }
        public string? Subject { get; set; }
        public DateTime? DateRangeStart { get; set; }
        public DateTime? DateRangeEnd { get; set; }
        public string? OrderBy { get; set; }        
        public string? OrderWithName { get; set; }
        public float? Progress { get; set; }
        public DateTime? LastActive {  get; set; }
        public int? PageNumber { get; set; } = 1;
        public int? PageSize { get; set; } = 10;
        
    }
}
