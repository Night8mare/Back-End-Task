using MediatR;
using StudentProgress.Application.Common.DTOs.AuthDTOs;
using StudentProgress.Application.Common.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Application.Services.Auth.Query.GetAuthProfile
{
    public class GetAuthProfileQuery : IRequest<Result<AuthProfileDTO>>
    {
    }
}
