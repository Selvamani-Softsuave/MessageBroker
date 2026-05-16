using RabbitMQ.API.Configuration;
using RabbitMQ.Worker;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<RabbitMqWorker>();

builder.Services.AddHostedService<AzureServiceBusWorker>();
builder.Services.Configure<RabbitMQSettings>(
    builder.Configuration.GetSection("RabbitMq"));

var host = builder.Build();
host.Run();
