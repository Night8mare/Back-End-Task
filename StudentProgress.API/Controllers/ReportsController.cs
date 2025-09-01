using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentProgress.API.Controllers.ControllerBases;
using StudentProgress.Application.Services.Reports.Query.ExportCSV;

namespace StudentProgress.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ApiControllerBase
    {
        public ReportsController(ISender mediator, IHttpContextAccessor token) : base(mediator, token)
        { }
        [Authorize]
        [HttpGet("student-export")]
        public async Task<IActionResult> ExportStudentCSV()
        {
            var export = await Mediator.Send(new ExportCSVQuery());
            if (export == null)
                return BadRequest();
            return File(export, "text/csv", "student-progress-export.csv");
        }
    }
}
