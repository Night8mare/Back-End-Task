using StudentProgress.Application.Services.Users.Query.GetStudentTeacher;
using StudentProgress.Domain.Entities;
using StudentProgress.Domain.Specifications.BaseSpecifications;

namespace StudentProgress.Application.Common.Specifications.Users
{
    public class UserGetStudentCountAssinedToTeacherSpecification : Specification<StudentUserSubject>
    {
        public UserGetStudentCountAssinedToTeacherSpecification(GetStudentTeacherQuery query)
        {
            AddInclude(u => u.Student);
            AddInclude(u => u.User);
            AddCriteria(u => u.User.Id == query.UserId);
            ApplyDistinctBy(s => s.StudentId);
            ApplyNoTracking();
        }
    }
}
