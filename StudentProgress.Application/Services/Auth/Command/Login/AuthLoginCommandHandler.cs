using AutoMapper;
using MediatR;
using StudentProgress.Application.Common.DTOs.AuthDTOs;
using StudentProgress.Application.Common.Exceptions;
using StudentProgress.Application.Common.Services.Tokens;
using StudentProgress.Application.Common.Specifications.Auth;
using StudentProgress.Domain.Entities;
using StudentProgress.Domain.Repository.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Application.Services.Auth.Command.Login
{
    public class AuthLoginCommandHandler : IRequestHandler<AuthLoginCommand, Result<AuthLoginDTO>>
    {
        #region Field
        private readonly IGenericRepository<User> _repository;
        private readonly IMapper _mapper;
        private readonly ITokenService _tokenService;
        #endregion
        #region Constructor
        public AuthLoginCommandHandler(IGenericRepository<User> repository, IMapper mapper, ITokenService tokenService)
        {
            _repository = repository;
            _mapper = mapper;
            _tokenService = tokenService;
        }
        #endregion
        #region Handler Function
        public async Task<Result<AuthLoginDTO>> Handle(AuthLoginCommand request, CancellationToken cancellationToken)
        {
            var spec = new AuthLoginSpecification(request);
            var user = await _repository.GetBySpecAsync(spec);
            if (user == null)
                return Result<AuthLoginDTO>.Failure(null, "Invalid username or password", ErrorType.BadRequest);
            var userMap = _mapper.Map<AuthLoginDTO>(user);
            userMap.Token = _tokenService.CreateToken(user);
            return Result<AuthLoginDTO>.Success(userMap);
        }
        #endregion
    }
}
