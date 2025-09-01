using StudentProgress.Application.Services.Students.Query.GetStudentById;
using StudentProgress.Domain.Entities;
using StudentProgress.Domain.Specifications.BaseSpecifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Application.Common.Specifications.Students
{
    public class StudentGetByIdSpecification : Specification<Student>
    {
        public StudentGetByIdSpecification(GetStudentByIdQuery query)
        {
            AddCriteria(u => u.Id == query.StudentId.Value);
            ApplyNoTracking();
        }
    }
}
