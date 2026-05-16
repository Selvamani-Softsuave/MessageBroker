namespace RabbitMQ.API.Configuration
{
    public class RabbitMQSettings
    {
        public string Host { get; set; } = default!;
        public string Username { get; set; } = default!;
        public string Password { get; set; } = default!;
        public string QueueName { get; set; } = default!;
    }
}
