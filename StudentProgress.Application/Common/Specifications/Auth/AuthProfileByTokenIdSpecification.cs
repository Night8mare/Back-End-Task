using StudentProgress.Domain.Entities;
using StudentProgress.Domain.Specifications.BaseSpecifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Application.Common.Specifications.Auth
{
    public class AuthProfileByTokenIdSpecification : Specification<User>
    {
        public AuthProfileByTokenIdSpecification(int id)
        {
            AddCriteria(u => u.Id == id);
            ApplyNoTracking();
        }
    }
}
