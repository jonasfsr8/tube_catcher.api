using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using tube_catcher.module.Interfaces;
using tube_catcher.root.DTOs;

namespace tube_catcher.root.RabbitMq
{
    public class RabbitMqConnection : IRabbitMqConnection
    {
        private IConnection? _connection;

        private readonly RabbitMqSettingsDto _settings;
        private readonly ILogger<RabbitMqConnection> _logger;
        private readonly ConnectionFactory _factory;

        private readonly SemaphoreSlim _lock = new(1, 1);

        public RabbitMqConnection(
            IOptions<RabbitMqSettingsDto> settings,
            ILogger<RabbitMqConnection> logger)
        {
            _settings = settings.Value;
            _logger = logger;

            _factory = new ConnectionFactory
            {
                HostName = _settings.HostName,
                UserName = _settings.UserName,
                Password = _settings.Password,
                Port = _settings.Port,

                AutomaticRecoveryEnabled = true,
                NetworkRecoveryInterval = TimeSpan.FromSeconds(10)
            };
        }

        public async Task Initialize()
        {
            await TryConnect();
        }

        private async Task TryConnect()
        {
            await _lock.WaitAsync();

            try
            {
                if (_connection != null && _connection.IsOpen)
                    return;

                _logger.LogInformation("[RabbitMQ] connecting...");

                _connection = await _factory.CreateConnectionAsync();

                _logger.LogInformation("[RabbitMQ] connected");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[RabbitMQ] connection failed");
            }
            finally
            {
                _lock.Release();
            }
        }        

        public async Task<IChannel> CreateChannel()
        {
            if (_connection == null || !_connection.IsOpen)
            {
                _logger.LogWarning(
                    "[RabbitMQ] connection closed, trying reconnect");

                await TryConnect();
            }

            if (_connection == null || !_connection.IsOpen)
            {
                throw new InvalidOperationException(
                    "RabbitMQ unavailable");
            }

            return await _connection.CreateChannelAsync();
        }

        public async Task<bool> IsConnected()
        {
            try
            {
                if (_connection == null || !_connection.IsOpen)
                {
                    await TryConnect();
                }

                if (_connection == null || !_connection.IsOpen)
                    return false;

                await using var channel =
                    await _connection.CreateChannelAsync();

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
