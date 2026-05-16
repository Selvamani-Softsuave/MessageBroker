using Azure.Messaging.ServiceBus;

namespace RabbitMQ.Worker
{
    public class AzureServiceBusWorker
        : BackgroundService
    {
        private readonly IConfiguration _configuration;

        public AzureServiceBusWorker(
            IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            var connectionString =
                _configuration[
                    "AzureServiceBus:ConnectionString"];

            var queueName =
                _configuration[
                    "AzureServiceBus:QueueName"];

            var client =
                new ServiceBusClient(connectionString);

            var processor =
                client.CreateProcessor(queueName);

            processor.ProcessMessageAsync += MessageHandler;

            processor.ProcessErrorAsync += ErrorHandler;

            await processor.StartProcessingAsync();

            Console.WriteLine(
                "Azure Service Bus Worker Started");

            await Task.Delay(
                Timeout.Infinite,
                stoppingToken);
        }

        private async Task MessageHandler(
            ProcessMessageEventArgs args)
        {
            var body =
                args.Message.Body.ToString();

            Console.WriteLine(
                $"[Azure Service Bus] {body}");

            await args.CompleteMessageAsync(
                args.Message);
        }

        private Task ErrorHandler(
            ProcessErrorEventArgs args)
        {
            Console.WriteLine(
                args.Exception.Message);

            return Task.CompletedTask;
        }
    }
}