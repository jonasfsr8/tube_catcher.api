using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using RabbitMQ.Client;
using System.Text;
using tube_catcher.core.Interfaces.Messages;
using tube_catcher.module.Interfaces;
using tube_catcher.root.DTOs;

namespace tube_catcher.root.RabbitMq
{
    public class RabbitMqPublisher<T> : IMessagePublisher<T>
    {
        private readonly IRabbitMqConnection _connection;
        private readonly RabbitMqSettingsDto _settings;
        private readonly ILogger<RabbitMqPublisher<T>> _logger;

        public RabbitMqPublisher(
            IRabbitMqConnection connection,
            IOptions<RabbitMqSettingsDto> settings,
            ILogger<RabbitMqPublisher<T>> logger)
        {
            _connection = connection;
            _settings = settings.Value;
            _logger = logger;
        }

        public async Task PublishAsync(T message)
        {
            try
            {
                await using var channel = await _connection.CreateChannel();

                await channel.QueueDeclareAsync(
                    queue: _settings.QueueName,
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    arguments: new Dictionary<string, object?>
                    {
                        { "x-queue-type", "classic" }
                    });

                var json = JsonConvert.SerializeObject(message);

                var body = Encoding.UTF8.GetBytes(json);

                await channel.BasicPublishAsync(
                    exchange: "",
                    routingKey: _settings.QueueName,
                    body: body);

                _logger.LogInformation("[RabbitMQ] message published to queue {Queue}", _settings.QueueName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[RabbitMQ] error publishing message");

                throw;
            }
        }
    }
}
