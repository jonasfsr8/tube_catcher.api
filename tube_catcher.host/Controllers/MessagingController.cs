using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using tube_catcher.module.Common;
using tube_catcher.module.DTOs;
using tube_catcher.module.Events.Message.Commands;
using tube_catcher.module.Events.Message.Queries;

namespace tube_catcher.host.Controllers
{
    [Route("messaging")]
    [ApiController]
    [Authorize]
    public class MessagingController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MessagingController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("url-tracking")]
        public async Task<IActionResult> SendPackage([FromBody] SendMessageRequest command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);

            return StatusCode((int)HttpStatusCode.OK,
                ApiResponse<SendMessageResponse>.SuccessResponse(result, "Successfully sent."));
        }

        [HttpGet("formats")]
        public IActionResult GetFormats()
        {
            var formats = new FormatOptionDto
            {
                Audio = new List<MediaFormatDto>
                {
                    new MediaFormatDto{Type = "mp3", Quality = "best"}
                },
                Video = new List<MediaFormatDto>
                {
                    new MediaFormatDto { Type = "mp4", Quality = "720p" },
                    new MediaFormatDto { Type = "mp4", Quality = "1080p" },
                    new MediaFormatDto { Type = "mp4", Quality = "1440p" },
                    new MediaFormatDto { Type = "mp4", Quality = "2160p" }
                }
            };

            return StatusCode((int)HttpStatusCode.OK,
                ApiResponse<FormatOptionDto>.SuccessResponse(formats, "List retrieved successfully."));
        }

        [HttpGet("status-connection-rabbitmq")]
        public async Task<IActionResult> GetStatus(CancellationToken cancellationToken)
        {
            var isConnected = await _mediator.Send(new GetSourceMessagingStatusRquest(), cancellationToken);

            var message = isConnected
                ? "RabbitMQ is connected."
                : "RabbitMQ is NOT connected.";

            return StatusCode((int)HttpStatusCode.OK,
                ApiResponse<bool>.SuccessResponse(isConnected, message));
        }
    }
}
