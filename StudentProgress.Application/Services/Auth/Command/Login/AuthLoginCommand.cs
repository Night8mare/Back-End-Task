using MediatR;
using StudentProgress.Application.Common.DTOs.AuthDTOs;
using StudentProgress.Application.Common.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Application.Services.Auth.Command.Login
{
    public class AuthLoginCommand : IRequest<Result<AuthLoginDTO>>
    {
        public string UserName { get; set; }
        public string Password { get; set; }
    }
}
