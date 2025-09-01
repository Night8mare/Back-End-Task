using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using StudentProgress.Application.Common.DTOs.AuthDTOs;
using StudentProgress.Application.Common.Exceptions;
using StudentProgress.Application.Common.Services.Tokens;
using StudentProgress.Application.Common.Specifications.Auth;
using StudentProgress.Domain.Entities;
using StudentProgress.Domain.Repository.Generic;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Application.Services.Auth.Query.GetAuthProfile
{
    public class GetAuthProfileQueryHandler : IRequestHandler<GetAuthProfileQuery, Result<AuthProfileDTO>>
    {
        #region Field
        private readonly IGenericRepository<User> _repository;
        private readonly IMapper _mapper;
        private readonly ITokenService _tokenService;
        #endregion
        #region Constructor
        public GetAuthProfileQueryHandler(IGenericRepository<User> repository, IMapper mapper, ITokenService tokenService)
        {
            _repository = repository;
            _mapper = mapper;
            _tokenService = tokenService;
        }
        #endregion
        #region Handler Function
        public async Task<Result<AuthProfileDTO>> Handle(GetAuthProfileQuery request, CancellationToken cancellationToken)
        {
            var userId = _tokenService.UserId;
            var spec = new AuthProfileByTokenIdSpecification(userId);
            var user = await _repository.GetBySpecAsync(spec);
            if (user == null)
                return Result<AuthProfileDTO>.Failure(null, "User not found", ErrorType.NotFound);
            var userMap = _mapper.Map<AuthProfileDTO>(user);
            userMap.Permissions = GetPermissionsFromRole(userMap.Role);

            return Result<AuthProfileDTO>.Success(userMap);
        }
        #endregion
        private List<string> GetPermissionsFromRole(string role)
        {
            return role switch
            {
                "Admin" => new List<string> { "GET /api/students", "GET /api/students/{id}", "GET /api/students/{id}/progress", "POST /api/students/{id}/progress" },
                "Teacher" => new List<string> { "GET /api/students", "GET /api/students/{id}", "GET /api/students/{id}/progress", "POST /api/students/{id}/progress" },
                _ => new List<string>()
            };
        }
    }

}

