using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using tube_catcher.module.Common;
using tube_catcher.module.Events.Users.Commands.Create;

namespace tube_catcher.host.Controllers
{
    [Route("registration")]
    [ApiController]
    public class RegistrationController : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> Add([FromServices] IMediator mediator, [FromBody] CreateUserRequest command, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(command, cancellationToken);

            return StatusCode((int)HttpStatusCode.Created,
                ApiResponse<CreateUserResponse>.SuccessResponse(result, "Successfully registered."));
        }
    }
}
