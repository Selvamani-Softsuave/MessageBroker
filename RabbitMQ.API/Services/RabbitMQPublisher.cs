using Microsoft.Extensions.Options;
using ProducerApi.Models;
using RabbitMQ.API.Configuration;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace RabbitMQ.API.Services
{
    public class RabbitMQPublisher
    {
        private readonly RabbitMQSettings _settings;

        public RabbitMQPublisher(IOptions<RabbitMQSettings> options)
        {
            _settings = options.Value;
        }

        public async Task PublishAsync(ShipmentMessage message)
        {
            var factory = new ConnectionFactory
            {
                HostName = _settings.Host,
                UserName = _settings.Username,
                Password = _settings.Password
            };

            await using var connection =
                await factory.CreateConnectionAsync();

            await using var channel =
                await connection.CreateChannelAsync();

            await channel.QueueDeclareAsync(
                queue: _settings.QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false);

            var json = JsonSerializer.Serialize(message);

            var body = Encoding.UTF8.GetBytes(json);

            var properties = new BasicProperties
            {
                Persistent = true
            };

            await channel.BasicPublishAsync(
                exchange: "",
                routingKey: _settings.QueueName,
                mandatory: false,
                basicProperties: properties,
                body: body);

            Console.WriteLine($"Published: {json}");
        }
    }
}