using MediatR;
using StudentProgress.Application.Common.DTOs.StudentDTOs;
using StudentProgress.Application.Common.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Application.Services.Students.Query.GetStudentById
{
    public class GetStudentByIdQuery : IRequest<Result<GetStudentDTO>>
    {
        public int? StudentId { get; set; }
    }
}
