using StudentProgress.Application.Services.Students.Query.GetStudentProgressById;
using StudentProgress.Domain.Entities;
using StudentProgress.Domain.Specifications.BaseSpecifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Application.Common.Specifications.Students
{
    public class StudentGetProgressByIdSpecification : Specification<StudentProgresses>
    {
        public StudentGetProgressByIdSpecification(GetStudentProgressByIdQuery query)
        {
            AddInclude(u => u.StudentUserSubject);
            AddInclude(u => u.StudentUserSubject.Student);
            AddInclude(u => u.StudentUserSubject.User);
            AddInclude(u => u.StudentUserSubject.Subject);
            AddCriteria(u => u.StudentUserSubject.Student.Id == query.StudentId);
            ApplyNoTracking();
        }
    }
}
