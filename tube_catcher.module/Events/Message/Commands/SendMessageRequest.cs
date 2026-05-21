using MediatR;

namespace tube_catcher.module.Events.Message.Commands
{
    public class SendMessageRequest : IRequest<SendMessageResponse>
    {
        public string Payload { get; set; }
        public string Format { get; set; }
    }
}
