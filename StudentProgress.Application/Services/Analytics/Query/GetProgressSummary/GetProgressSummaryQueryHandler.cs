using MediatR;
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

namespace StudentProgress.Application.Services.Analytics.Query.GetProgressSummary
{
    public class GetProgressSummaryQueryHandler : IRequestHandler<GetProgressSummaryQuery, Result<ProgressTrendDTO>>
    {
        #region Field
        private readonly IGenericRepository<StudentProgresses> _repository;
        #endregion
        #region Constructor
        public GetProgressSummaryQueryHandler(IGenericRepository<StudentProgresses> repository)
        {
            _repository = repository;
        }
        #endregion
        #region Handler Function
        public async Task<Result<ProgressTrendDTO>> Handle(GetProgressSummaryQuery request, CancellationToken cancellationToken)
        {
            var spec = new GetProgressSummarySpecification(request.Date);
            var progress = await _repository.GetAllWithSpecAsync(spec);
            if (!progress.Any())
                return Result<ProgressTrendDTO>.Failure(null, "Data not found", ErrorType.NotFound);
            var progressDTO = new ProgressTrendDTO(
                date: request.Date,
                avgCompletion: progress.Average(u => u.AssignmentCompletionRate),
                avgAssessmentScore: progress.Average(u => u.AssessmentScore),
                studentsActive: progress.Count()
                );
            return Result<ProgressTrendDTO>.Success(progressDTO);
        }
        #endregion
    }
}
