using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using RabbitMQ.API.Configuration;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace RabbitMQ.Worker
{
    public class RabbitMqWorker : BackgroundService
    {
        private readonly RabbitMQSettings _settings;

        public RabbitMqWorker(IOptions<RabbitMQSettings> options)
        {
            _settings = options.Value;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var factory = new ConnectionFactory
            {
                HostName = _settings.Host,
                UserName = _settings.Username,
                Password = _settings.Password
            };

            var connection = await factory.CreateConnectionAsync(stoppingToken);

            var channel = await connection.CreateChannelAsync();

            await channel.QueueDeclareAsync(
                queue: _settings.QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false);

            await channel.BasicQosAsync(
                prefetchSize: 0,
                prefetchCount: 1,
                global: false);

            var consumer = new AsyncEventingBasicConsumer(channel);

            consumer.ReceivedAsync += async (sender, ea) =>
            {
                try
                {
                    var body = ea.Body.ToArray();

                    var json = Encoding.UTF8.GetString(body);

                    Console.WriteLine("=================================");
                    Console.WriteLine($"Received: {json}");
                    Console.WriteLine("=================================");

                    // ACK message
                    await channel.BasicAckAsync(
                        deliveryTag: ea.DeliveryTag,
                        multiple: false);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");

                    // Optional: Reject message
                    await channel.BasicNackAsync(
                        deliveryTag: ea.DeliveryTag,
                        multiple: false,
                        requeue: true);
                }
            };

            await channel.BasicConsumeAsync(
                queue: _settings.QueueName,
                autoAck: false,
                consumer: consumer);

            Console.WriteLine("RabbitMQ Consumer Started...");

            // Keep worker alive
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
    }
}