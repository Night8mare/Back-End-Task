using MediatR;
using StudentProgress.Application.Common.DTOs.Analytics;
using StudentProgress.Application.Common.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProgress.Application.Services.Analytics.Query.GetProgressSummary
{
    public class GetProgressSummaryQuery : IRequest<Result<ProgressTrendDTO>>
    {
        public DateTime Date {  get; set; }
    }
}
