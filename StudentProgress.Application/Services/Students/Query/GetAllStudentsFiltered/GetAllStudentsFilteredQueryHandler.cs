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

namespace StudentProgress.Application.Services.Students.Query.GetAllStudentsFiltered
{
    public class GetAllStudentsFilteredQueryHandler : IRequestHandler<GetAllStudentsFilteredQuery, MetaResult<IEnumerable<GetStudentProgressDTOs>>>
    {
        #region Field
        private readonly IGenericRepository<StudentProgresses> _repository;
        private readonly IMapper _mapper;
        #endregion
        #region Constructor
        public GetAllStudentsFilteredQueryHandler(IGenericRepository<StudentProgresses> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        #endregion
        #region Handler Function
        public async Task<MetaResult<IEnumerable<GetStudentProgressDTOs>>> Handle(GetAllStudentsFilteredQuery request, CancellationToken cancellationToken)
        {
            var spec = new StudentGetAllWithSpecification(request);
            var getStudentList = await _repository.GetAllPagedWithSpecAsync(spec);
            var specCount = new StudentGetAllWithCountSpecification(request);
            var studentListCount = await _repository.GetAllCountWithSpecAsync(specCount);
            if (getStudentList.Count() == 0)
            {
                return MetaResult<IEnumerable<GetStudentProgressDTOs>>.Failure(null, "Data not found", 0, 0, ErrorType.NotFound);
            }
            var studentList = _mapper.Map<IEnumerable<GetStudentProgressDTOs>>(getStudentList);
            return MetaResult<IEnumerable<GetStudentProgressDTOs>>.Success(studentList, request.PageNumber.Value, studentListCount / request.PageSize.Value);
        }
        #endregion
    }
}
