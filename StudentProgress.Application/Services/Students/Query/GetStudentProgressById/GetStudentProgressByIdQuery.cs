using MediatR;
using StudentProgress.Application.Common.DTOs.StudentDTOs;
using StudentProgress.Application.Common.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Application.Services.Students.Query.GetStudentProgressById
{
    public class GetStudentProgressByIdQuery : IRequest<Result<GetStudentProgressDTOs>>
    {
        public int StudentId { get; set; }
    }
}
