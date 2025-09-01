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

namespace StudentProgress.Application.Services.Students.Query.GetStudentById
{
    public class GetStudentByIdQueryHandler : IRequestHandler<GetStudentByIdQuery, Result<GetStudentDTO>>
    {
        #region Field
        private readonly IGenericRepository<Student> _repository;
        private readonly IMapper _mapper;
        #endregion
        #region Constructor
        public GetStudentByIdQueryHandler(IGenericRepository<Student> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        #endregion
        #region Handler Function
        public async Task<Result<GetStudentDTO>> Handle(GetStudentByIdQuery request, CancellationToken cancellationToken)
        {
            var spec = new StudentGetByIdSpecification(request);
            var student = await _repository.GetBySpecAsync(spec);
            if (student == null)
            {
                return Result<GetStudentDTO>.Failure(null, "Student not found", ErrorType.NotFound);
            }
            var studentMap = _mapper.Map<GetStudentDTO>(student);
            return Result<GetStudentDTO>.Success(studentMap);
        }
        #endregion
    }
}
