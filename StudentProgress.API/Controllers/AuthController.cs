using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentProgress.API.Controllers.ControllerBases;
using StudentProgress.Application.Common.Exceptions;
using StudentProgress.Application.Services.Auth.Command.Login;
using StudentProgress.Application.Services.Auth.Query.GetAuthProfile;

namespace StudentProgress.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ApiControllerBase
    {
        public AuthController(ISender mediator, IHttpContextAccessor token) : base(mediator,token)
        { }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody]AuthLoginCommand command)
        {
            var user = await Mediator.Send(command);
            if (user.IsFailure)
            {
                return ValidationResultHandler.Handle(user);
            }
            return Ok(user);
        }
        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var user = await Mediator.Send(new GetAuthProfileQuery());
            if (user.IsFailure)
            {
                return ValidationResultHandler.Handle(user);
            }
            return Ok(user);
        }
    }
}
