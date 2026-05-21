using MediatR;
using tube_catcher.module.Interfaces;

namespace tube_catcher.module.Events.Message.Queries
{
    public class GetSourceMessagingStatusHandler : IRequestHandler<GetSourceMessagingStatusRquest, bool>
    {
        private readonly IRabbitMqConnection _rabbitMqConnection;

        public GetSourceMessagingStatusHandler(IRabbitMqConnection rabbitMqConnection)
        {
            _rabbitMqConnection = rabbitMqConnection;
        }

        public Task<bool> Handle(GetSourceMessagingStatusRquest request, CancellationToken cancellationToken)
        {
            return _rabbitMqConnection.IsConnected();
        }
    }
}
