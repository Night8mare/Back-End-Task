using StudentProgress.Domain.Entities;
using StudentProgress.Domain.Specifications.BaseSpecifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Application.Common.Specifications.Reports
{
    public class ExportCSVSpecification : Specification<StudentProgresses>
    {
        public ExportCSVSpecification() 
        {
            AddInclude(u => u.StudentUserSubject);
            AddInclude(u => u.StudentUserSubject.Student);
            AddInclude(u => u.StudentUserSubject.Subject);
        }
    }
}
