using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentProgress.API.Controllers.ControllerBases;
using StudentProgress.Application.Common.Exceptions;
using StudentProgress.Application.Services.Students.Command.Update.UpdateStudentProgress;
using StudentProgress.Application.Services.Students.Query.GetAllStudentsFiltered;
using StudentProgress.Application.Services.Students.Query.GetStudentById;
using StudentProgress.Application.Services.Students.Query.GetStudentProgressById;

namespace StudentProgress.API.Controllers
{
    [Route("api/[controller]")]    
    [ApiController]
    public class StudentsController : ApiControllerBase
    {
        public StudentsController(ISender mediator, IHttpContextAccessor token) : base(mediator, token)
        { }
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAllStudent([FromQuery] GetAllStudentsFilteredQuery query)
        {
            var student = await Mediator.Send(query);
            if (student.IsFailure)
            {
                return ValidationResultHandler.Handle(student);
            }
            return Ok(student);
        }
        [Authorize]
        [HttpGet("{StudentId}")]
        public async Task<IActionResult> GetStudentById([FromRoute] GetStudentByIdQuery query)
        {
            var student = await Mediator.Send(query);
            if (student.IsFailure)
            {
                return ValidationResultHandler.Handle(student);
            }
            return Ok(student);
        }
        [Authorize]
        [HttpGet("{StudentId}/progess")]
        public async Task<IActionResult> GetStudentProgressById([FromRoute] GetStudentProgressByIdQuery query)
        {
            var student = await Mediator.Send(query);
            if (student.IsFailure)
            {
                return ValidationResultHandler.Handle(student);
            }
            return Ok(student);
        }
        [Authorize]
        [HttpPost("{StudentId}/progress")]
        public async Task<IActionResult> UpdateStudentProgress([FromRoute]int StudentId,[FromQuery] UpdateStudentProgressCommand query)
        {
            query.StudentId = StudentId;
            var student = await Mediator.Send(query);
            if (student.IsFailure)
            {
                return ValidationResultHandler.Handle(student);
            }
            return Ok(student);
        }
    }
}
