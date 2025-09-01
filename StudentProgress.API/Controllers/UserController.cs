using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentProgress.API.Controllers.ControllerBases;
using StudentProgress.Application.Common.Exceptions;
using StudentProgress.Application.Services.Users.Query.GetStudentTeacher;

namespace StudentProgress.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ApiControllerBase
    {
        public UserController(ISender mediator, IHttpContextAccessor token) : base(mediator, token) { }
        [Authorize]
        [HttpGet("{UserId}/students")]
        public async Task<IActionResult> GetStudentTeacher([FromRoute]GetStudentTeacherQuery query)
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
