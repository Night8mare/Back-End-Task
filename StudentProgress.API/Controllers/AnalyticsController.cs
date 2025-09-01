using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentProgress.API.Controllers.ControllerBases;
using StudentProgress.Application.Common.Exceptions;
using StudentProgress.Application.Services.Analytics.Query.GetGradeSummary;
using StudentProgress.Application.Services.Analytics.Query.GetProgressSummary;

namespace StudentProgress.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnalyticsController : ApiControllerBase
    {
        public AnalyticsController(ISender mediator, IHttpContextAccessor token) : base(mediator, token)
        { }
        [Authorize]
        [HttpGet("class-summary")]
        public async Task<IActionResult> GetClassSummary([FromQuery] GetGradeSummaryQuery query)
        {
            var student = await Mediator.Send(query);
            if (student.IsFailure)
            {
                return ValidationResultHandler.Handle(student);
            }
            return Ok(student);
        }
        [Authorize]
        [HttpGet("progress-trends")]
        public async Task<IActionResult> GetProgressTrends([FromQuery] GetProgressSummaryQuery query)
        {
            var student = await Mediator.Send(query);
            if (student.IsFailure)
            {
                return ValidationResultHandler.Handle(student);
            }
            return Ok(student);
        }
    }
}
