using RabbitMQ.API.Configuration;
using RabbitMQ.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();

// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// RabbitMQ
builder.Services.AddSingleton<RabbitMQPublisher>();

builder.Services.Configure<RabbitMQSettings>(
    builder.Configuration.GetSection("RabbitMq"));

builder.Services.AddSingleton<
    AzureServiceBusPublisher>();

builder.Services.AddSingleton<
    QueueInitializer>();

var app = builder.Build();

// Configure HTTP pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "RabbitMQ API V1");

        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var initializer =
        scope.ServiceProvider
             .GetRequiredService<QueueInitializer>();

    await initializer.InitializeAsync();
}

app.Run();