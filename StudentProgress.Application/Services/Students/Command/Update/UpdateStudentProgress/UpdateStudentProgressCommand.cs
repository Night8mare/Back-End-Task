using MediatR;
using StudentProgress.Application.Common.DTOs;
using StudentProgress.Application.Common.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Application.Services.Students.Command.Update.UpdateStudentProgress
{
    public class UpdateStudentProgressCommand : IRequest<Result<List<string>>>
    {
        public int StudentId { get; set; }
        public string? ActivityPattern { get; set; }
        public float? CompletionPercentage { get; set; }
        public float? PerformanceScore { get; set; }
        public float? TimeSpentHours { get; set; }
        public float? AssignmentCompletionRate { get; set; }
        public float? AssessmentScore { get; set; }
        public DateTime? LastActivityDate { get; set; }
    }
}
