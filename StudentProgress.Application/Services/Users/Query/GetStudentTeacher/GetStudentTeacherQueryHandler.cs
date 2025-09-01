using AutoMapper;
using MediatR;
using StudentProgress.Application.Common.DTOs.Users;
using StudentProgress.Application.Common.Exceptions;
using StudentProgress.Application.Common.Specifications.Users;
using StudentProgress.Domain.Entities;
using StudentProgress.Domain.Repository.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Application.Services.Users.Query.GetStudentTeacher
{
    public class GetStudentTeacherQueryHandler : IRequestHandler<GetStudentTeacherQuery, MetaResult<IEnumerable<StudentTeacherDTO>>>
    {
        #region Field
        private readonly IGenericRepository<StudentUserSubject> _repository;
        private readonly IMapper _mapper;
        #endregion
        #region Constructor
        public GetStudentTeacherQueryHandler(IGenericRepository<StudentUserSubject> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        #endregion
        #region Handler Function
        public async Task<MetaResult<IEnumerable<StudentTeacherDTO>>> Handle(GetStudentTeacherQuery request, CancellationToken cancellationToken)
        {
            var spec = new UserGetStudentAssinedToTeacherSpecification(request);
            var student = await _repository.GetAllPagedWithSpecAsync(spec);
            if (student == null)
                return MetaResult<IEnumerable<StudentTeacherDTO>>.Failure(null, "Student not found", 0, 0,ErrorType.NotFound);
            var specCount = new UserGetStudentCountAssinedToTeacherSpecification(request);
            var studentCount = await _repository.GetAllCountWithSpecAsync(specCount);
            var studentMap = _mapper.Map<List<StudentTeacherDTO>>(student);
            return MetaResult<IEnumerable<StudentTeacherDTO>>.Success(studentMap, request.pageNumber, studentCount/request.pageSize);
        }
        #endregion
    }
}
