using Microsoft.AspNetCore.Mvc;
using ProducerApi.Models;
using RabbitMQ.API.Services;

namespace RabbitMQ.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AzureServiceBusController : ControllerBase
    {
        private readonly AzureServiceBusPublisher
            _publisher;

        public AzureServiceBusController(
            AzureServiceBusPublisher publisher)
        {
            _publisher = publisher;
        }

        [HttpPost]
        public async Task<IActionResult> Publish(
            ShipmentMessage message)
        {
            message.CreatedAt = DateTime.UtcNow;

            await _publisher.PublishAsync(message);

            return Ok(new
            {
                Success = true,
                Message =
                    "Published to Azure Service Bus"
            });
        }
    }
}