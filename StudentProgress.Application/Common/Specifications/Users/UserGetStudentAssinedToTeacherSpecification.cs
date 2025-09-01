using StudentProgress.Application.Services.Users.Query.GetStudentTeacher;
using StudentProgress.Domain.Entities;
using StudentProgress.Domain.Specifications.BaseSpecifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Application.Common.Specifications.Users
{
    public class UserGetStudentAssinedToTeacherSpecification : Specification<StudentUserSubject>
    {
        public UserGetStudentAssinedToTeacherSpecification(GetStudentTeacherQuery query)
        {
            AddInclude(u => u.Student);
            AddInclude(u => u.User);
            AddCriteria(u => u.User.Id == query.UserId);
            ApplyDistinctBy(s => s.StudentId);
            ApplyPaging(query.pageNumber, query.pageSize);
            ApplyNoTracking();
        }
    }
}
