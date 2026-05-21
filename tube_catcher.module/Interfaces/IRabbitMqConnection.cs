using RabbitMQ.Client;

namespace tube_catcher.module.Interfaces
{
    public interface IRabbitMqConnection
    {
        Task Initialize();
        Task<IChannel> CreateChannel();
        Task<bool> IsConnected();
    }
}
