using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using tube_catcher.module.Common;
using tube_catcher.module.Events.Authentication;

namespace tube_catcher.host.Controllers
{
    [Route("auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromServices] IMediator mediator, LoginCommand command)
        {
            var result = await mediator.Send(command);

            return StatusCode((int)HttpStatusCode.OK,
                ApiResponse<JwtTokenResult>.SuccessResponse(result, "Successfully logged in."));
        }
    }
}
