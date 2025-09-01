using StudentProgress.Domain.Entities;
using StudentProgress.Domain.Specifications.BaseSpecifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Application.Common.Specifications.Analytics
{
    public class GetProgressSummarySpecification : Specification<StudentProgresses>
    {
        public GetProgressSummarySpecification(DateTime date)
        {
            AddInclude(u => u.StudentUserSubject.Student);
            AddCriteria(u => u.LastActivityDate == date && u.StudentUserSubject.Student.ActivityPattern == "Dailyactive");
        }
    }
}
