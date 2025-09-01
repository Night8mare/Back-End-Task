using MediatR;
using StudentProgress.Application.Common.DTOs.Users;
using StudentProgress.Application.Common.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Application.Services.Users.Query.GetStudentTeacher
{
    public class GetStudentTeacherQuery : IRequest<MetaResult<IEnumerable<StudentTeacherDTO>>>
    {
        public int UserId {  get; set; }
        public int pageNumber { get; set; } = 1;
        public int pageSize { get; set; } = 10;
    }
}
