using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using StudentProgress.Application.Common.DTOs.Analytics;
using StudentProgress.Application.Common.Exceptions;
using StudentProgress.Application.Common.Specifications.Analytics;
using StudentProgress.Domain.Entities;
using StudentProgress.Domain.Repository.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Application.Services.Analytics.Query.GetGradeSummary
{
    public class GetGradeSummaryQueryHandler : IRequestHandler<GetGradeSummaryQuery, Result<ClassSummaryDTO>>
    {
        #region Field
        private readonly IGenericRepository<StudentProgresses> _repository;
        private readonly IMapper _mapper;
        #endregion
        #region Constructor
        public GetGradeSummaryQueryHandler(IGenericRepository<StudentProgresses> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        #endregion
        #region Handler Function
        public async Task<Result<ClassSummaryDTO>> Handle(GetGradeSummaryQuery request, CancellationToken cancellationToken)
        {
            var gradeSpec = new GetClassSpecification(request.Grade);
            var grade = await _repository.GetAllWithSpecAsync(gradeSpec);
            if (grade == null)
                return Result<ClassSummaryDTO>.Failure(null, "Grade not found", ErrorType.NotFound);
            var ClassDTO = new ClassSummaryDTO(
                grade: request.Grade,
                averageCompletionPercentage: grade.Average(u => u.CompletionPercentage),
                averagePerformanceScore: grade.Average(u => u.PerformanceScore),
                averageTimeSpentHours: grade.Average(u => u.TimeSpentHours),
                averageAssignmentCompletionRate: grade.Average(u => u.AssignmentCompletionRate),
                averageAssessmentScore: grade.Average(u => u.AssessmentScore)
                );
            return Result<ClassSummaryDTO>.Success(ClassDTO);
        }
        #endregion
    }
}
