using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProducerApi.Models;
using RabbitMQ.API.Services;

namespace RabbitMQ.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShipmentController : ControllerBase
    {
        private readonly RabbitMQPublisher _publisher;

        public ShipmentController(RabbitMQPublisher publisher)
        {
            _publisher = publisher;
        }

        [HttpPost]
        public async Task<IActionResult> PublishShipment(ShipmentMessage message)
        {
            message.CreatedAt = DateTime.UtcNow;

            await _publisher.PublishAsync(message);

            return Ok(new
            {
                Success = true,
                Message = "Shipment message published"
            });
        }
    }
}
