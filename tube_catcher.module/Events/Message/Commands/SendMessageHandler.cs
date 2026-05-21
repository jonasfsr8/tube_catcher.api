using AutoMapper;
using MediatR;
using tube_catcher.core.Interfaces.Messages;
using tube_catcher.module.DTOs;

namespace tube_catcher.module.Events.Message.Commands
{
    public class SendMessageHandler : IRequestHandler<SendMessageRequest, SendMessageResponse>
    {
        private readonly IMessagePublisher<EnvelopeDto> _publisher;
        private readonly IMapper _mapper;

        public SendMessageHandler(IMessagePublisher<EnvelopeDto> publisher, IMapper mapper)
        {
            _publisher = publisher;
            _mapper = mapper;
        }

        public async Task<SendMessageResponse> Handle(SendMessageRequest command, CancellationToken cancellationToken)
        {
            var message = _mapper.Map<EnvelopeDto>(command);

            await _publisher.PublishAsync(message);

            return _mapper.Map<SendMessageResponse>(message);
        }
    }
}
