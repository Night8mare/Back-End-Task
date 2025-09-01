using AutoMapper;
using MediatR;
using StudentProgress.Application.Common.DTOs;
using StudentProgress.Application.Common.Exceptions;
using StudentProgress.Application.Common.Specifications.Students;
using StudentProgress.Domain.Entities;
using StudentProgress.Domain.Repository.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Application.Services.Students.Command.Update.UpdateStudentProgress
{
    public class UpdateStudentProgressCommandHandler : IRequestHandler<UpdateStudentProgressCommand, Result<List<string>>>
    {
        #region Field
        private readonly IGenericRepository<StudentProgresses> _repository;
        private readonly IMapper _mapper;
        #endregion
        #region Constructor
        public UpdateStudentProgressCommandHandler(IGenericRepository<StudentProgresses> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        #endregion
        #region Handler Function
        public async Task<Result<List<string>>> Handle(UpdateStudentProgressCommand request, CancellationToken cancellationToken)
        {
            var spec = new StudentPutProgressSpecification(request);
            var student = await _repository.GetBySpecAsync(spec);
            if (student == null)
            {
                return Result<List<string>>.Failure(null, "Student not found", ErrorType.NotFound);
            }
            var updateChanges = new List<string>();
            if (request.ActivityPattern != null)
            {
                student.StudentUserSubject.Student.ActivityPattern = request.ActivityPattern;
                updateChanges.Add("Activity Pattern Updated");
            }
            if (request.CompletionPercentage.HasValue)
            {
                student.CompletionPercentage = request.CompletionPercentage.Value;
                updateChanges.Add("Completion Percentage Updated");
            }
            if (request.PerformanceScore.HasValue)
            {
                student.PerformanceScore = request.PerformanceScore.Value;
                updateChanges.Add("Performance Score Updated");
            }
            if (request.TimeSpentHours.HasValue)
            {
                student.TimeSpentHours = request.TimeSpentHours.Value;
                updateChanges.Add("Time spent hours Updated");
            }
            if (request.AssignmentCompletionRate.HasValue)
            {
                student.AssignmentCompletionRate = request.AssignmentCompletionRate.Value;
                updateChanges.Add("Assignment Completion rate Updated");
            }
            if (request.AssessmentScore.HasValue)
            {
                student.AssessmentScore = request.AssessmentScore.Value;
                updateChanges.Add("Assessment score Updated");
            }
            if (request.LastActivityDate.HasValue)
            {
                student.LastActivityDate = request.LastActivityDate.Value;
                updateChanges.Add("Last Activity Date Updated");
            }
            if (updateChanges.Count() == 0)
                return Result<List<string>>.Failure(null, "No changes occured", ErrorType.None);
            var updateStudent = await _repository.UpdateAsync(student);
            if (updateStudent == 0)
                return Result<List<string>>.Failure(null, "No changes occured", ErrorType.None);
            return Result<List<string>>.Success(updateChanges);
        }
        #endregion
    }
}
