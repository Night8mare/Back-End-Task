using StudentProgress.Application.Services.Analytics.Query;
using StudentProgress.Application.Services.Users.Query.GetStudentTeacher;
using StudentProgress.Domain.Entities;
using StudentProgress.Domain.Specifications.BaseSpecifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Application.Common.Specifications.Analytics
{
    public class GetClassSpecification : Specification<StudentProgresses>
    {
        public GetClassSpecification(Grade grade)
        {
            AddInclude(u => u.StudentUserSubject);
            AddInclude(u => u.StudentUserSubject.Student);
            AddCriteria(u => u.StudentUserSubject.Student.Grade == grade);
        }
    }
}
