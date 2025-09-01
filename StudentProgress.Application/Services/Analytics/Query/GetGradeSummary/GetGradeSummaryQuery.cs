using MediatR;
using StudentProgress.Application.Common.DTOs.Analytics;
using StudentProgress.Application.Common.Exceptions;
using StudentProgress.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Application.Services.Analytics.Query.GetGradeSummary
{
    public class GetGradeSummaryQuery : IRequest<Result<ClassSummaryDTO>>
    {
        public Grade Grade { get; set; }
    }
}
