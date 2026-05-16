using Azure.Messaging.ServiceBus;
using ProducerApi.Models;
using System.Text.Json;

namespace RabbitMQ.API.Services
{
    public class AzureServiceBusPublisher
    {
        private readonly IConfiguration _configuration;

        public AzureServiceBusPublisher(
            IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task PublishAsync(
            ShipmentMessage message)
        {
            var connectionString =
                _configuration[
                    "AzureServiceBus:ConnectionString"];

            var queueName =
                _configuration[
                    "AzureServiceBus:QueueName"];

            await using var client =
                new ServiceBusClient(connectionString);

            var sender =
                client.CreateSender(queueName);

            var json =
                JsonSerializer.Serialize(message);

            var serviceBusMessage =
                new ServiceBusMessage(json);

            await sender.SendMessageAsync(
                serviceBusMessage);

            Console.WriteLine(
                $"Azure Service Bus Published: {json}");
        }
    }
}