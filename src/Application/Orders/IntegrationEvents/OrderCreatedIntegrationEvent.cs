namespace CleanArchitecture.Application.Orders.IntegrationEvents;

/// <summary>
/// Published to RabbitMQ (via MassTransit) after an order is created and persisted.
/// Consumed by the Worker to simulate a confirmation email and write an audit log.
/// Both WebApi (publisher) and Worker (consumer) reference this contract through
/// their shared dependency on Application.
/// </summary>
public class OrderCreatedIntegrationEvent
{
    public Guid OrderId { get; set; }
    public Guid CustomerId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public DateTimeOffset OrderDate { get; set; }
    public List<OrderCreatedIntegrationEventItem> Items { get; set; } = new();
}

public class OrderCreatedIntegrationEventItem
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
