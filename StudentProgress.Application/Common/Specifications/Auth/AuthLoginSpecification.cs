using StudentProgress.Application.Services.Auth.Command.Login;
using StudentProgress.Domain.Entities;
using StudentProgress.Domain.Specifications.BaseSpecifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Application.Common.Specifications.Auth
{
    public class AuthLoginSpecification : Specification<User>
    {
        public AuthLoginSpecification(AuthLoginCommand command)
        {
            AddCriteria(u => u.UserName == command.UserName && u.Password == command.Password);
            ApplyNoTracking();
        }
    }
}
