namespace ProducerApi.Models;

public class ShipmentMessage
{
    public string ShipmentId { get; set; } = default!;
    public string CustomerName { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
}