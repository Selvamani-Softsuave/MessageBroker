using Azure.Messaging.ServiceBus.Administration;

namespace RabbitMQ.API.Services
{
    public class QueueInitializer
    {
        private readonly IConfiguration _configuration;

        public QueueInitializer(
            IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task InitializeAsync()
        {
            var connectionString =
                _configuration[
                    "AzureServiceBus:ConnectionString"];

            var queueName =
                _configuration[
                    "AzureServiceBus:QueueName"];

            var adminClient =
                new ServiceBusAdministrationClient(
                    connectionString);

            var exists =
                await adminClient.QueueExistsAsync(
                    queueName);

            if (!exists)
            {
                await adminClient.CreateQueueAsync(
                    queueName);

                Console.WriteLine(
                    $"Queue Created: {queueName}");
            }
        }
    }
}