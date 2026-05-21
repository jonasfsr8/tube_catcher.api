using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using tube_catcher.module.Common;
using tube_catcher.module.Events.Users.Commands.Delete;
using tube_catcher.module.Events.Users.Commands.Update;
using tube_catcher.module.Events.Users.Queries.Get;
using tube_catcher.module.Events.Users.Queries.List;

namespace tube_catcher.host.Controllers
{
    [Route("user")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UserController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("get/{id:guid}")]
        public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
        {
            var command = new GetUserRequest { Id = id };

            var result = await _mediator.Send(command, cancellationToken);

            return StatusCode((int)HttpStatusCode.OK,
                ApiResponse<GetUserResponse>.SuccessResponse(result, "Successfully retrieved."));
        }

        [HttpGet("list")]
        public async Task<IActionResult> List(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new ListUserRequest(), cancellationToken);

            return StatusCode((int)HttpStatusCode.OK, 
                ApiResponse<IEnumerable<ListUserResponse>>.SuccessResponse(result, "Successfully retrieved."));
        }

        [HttpPut("update/{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUserRequest command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);

            return StatusCode((int)HttpStatusCode.OK,
                ApiResponse<UpdateUserResponse>.SuccessResponse(result, "Successfully updated."));
        }

        [HttpDelete("delete/{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var command = new DeleteUserRequest { Id = id };

            var result = await _mediator.Send(command, cancellationToken);

            return StatusCode((int)HttpStatusCode.OK, 
                ApiResponse<DeleteUserResponse>.SuccessResponse(result, "Successfully deleted."));
        }
    }
}
