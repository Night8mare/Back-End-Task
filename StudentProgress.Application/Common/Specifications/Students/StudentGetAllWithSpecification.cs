using StudentProgress.Application.Services.Students.Query.GetAllStudentsFiltered;
using StudentProgress.Domain.Entities;
using StudentProgress.Domain.Specifications.BaseSpecifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Application.Common.Specifications.Students
{
    public class StudentGetAllWithSpecification : Specification<StudentProgresses>
    {
        public StudentGetAllWithSpecification(GetAllStudentsFilteredQuery query)
        {
            AddInclude(u => u.StudentUserSubject);
            AddInclude(u => u.StudentUserSubject.Student);
            AddInclude(u => u.StudentUserSubject.User);
            AddInclude(u => u.StudentUserSubject.Subject);

            AddCriteria(u =>
                (!query.Grade.HasValue || u.StudentUserSubject.Student.Grade == query.Grade.Value) &&
                (string.IsNullOrEmpty(query.Subject) || u.StudentUserSubject.Subject.SubjectName == query.Subject) &&
                (!query.DateRangeStart.HasValue || u.LastActivityDate >= query.DateRangeStart.Value) &&
                (!query.DateRangeEnd.HasValue || u.LastActivityDate <= query.DateRangeEnd.Value) &&
                (string.IsNullOrEmpty(query.OrderWithName) || u.StudentUserSubject.Student.FullName == query.OrderWithName) &&
                (!query.Progress.HasValue || u.CompletionPercentage == query.Progress.Value) &&
                (!query.LastActive.HasValue || u.LastActivityDate >= query.LastActive.Value)
            );
            if (query.PageNumber.HasValue && query.PageSize.HasValue)
            {
                ApplyPaging(query.PageNumber.Value, query.PageSize.Value);
            }
            else if (query.PageNumber.HasValue)
                ApplyPaging(query.PageNumber.Value, 10);
            ApplyNoTracking();
        }
    }
}
