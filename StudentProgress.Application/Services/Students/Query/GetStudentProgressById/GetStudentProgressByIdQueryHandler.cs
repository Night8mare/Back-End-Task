using AutoMapper;
using MediatR;
using StudentProgress.Application.Common.DTOs.StudentDTOs;
using StudentProgress.Application.Common.Exceptions;
using StudentProgress.Application.Common.Specifications.Students;
using StudentProgress.Domain.Entities;
using StudentProgress.Domain.Repository.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Application.Services.Students.Query.GetStudentProgressById
{
    public class GetStudentProgressByIdQueryHandler : IRequestHandler<GetStudentProgressByIdQuery, Result<GetStudentProgressDTOs>>
    {
        #region Field
        private readonly IGenericRepository<StudentProgresses> _repository;
        private readonly IMapper _mapper;
        #endregion
        #region Constructor
        public GetStudentProgressByIdQueryHandler(IGenericRepository<StudentProgresses> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        #endregion
        #region Handler Function
        public async Task<Result<GetStudentProgressDTOs>> Handle(GetStudentProgressByIdQuery request, CancellationToken cancellationToken)
        {
            var spec = new StudentGetProgressByIdSpecification(request);
            var student = await _repository.GetBySpecAsync(spec);
            if (student == null )
            {
                return Result<GetStudentProgressDTOs>.Failure(null, "User not found", ErrorType.NotFound);
            }
            var studentMap = _mapper.Map<GetStudentProgressDTOs>(student);
            return Result<GetStudentProgressDTOs>.Success(studentMap);
        }
        #endregion
    }
}
