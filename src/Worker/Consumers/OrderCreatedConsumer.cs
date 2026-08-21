using System.Text.Json;
using CleanArchitecture.Application.Orders.IntegrationEvents;
using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Infrastructure.Persistence;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace CleanArchitecture.Worker.Consumers;

/// <summary>
/// Consumes OrderCreatedIntegrationEvent from RabbitMQ: simulates sending a confirmation
/// email (logged, not actually sent) and writes a durable audit log entry. MassTransit's
/// retry policy (configured in Infrastructure.AddMessaging) retries transient failures a
/// few times before the message is moved to the endpoint's error (dead-letter) queue.
/// </summary>
public class OrderCreatedConsumer : IConsumer<OrderCreatedIntegrationEvent>
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<OrderCreatedConsumer> _logger;

    public OrderCreatedConsumer(ApplicationDbContext context, ILogger<OrderCreatedConsumer> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<OrderCreatedIntegrationEvent> context)
    {
        var message = context.Message;

        _logger.LogInformation(
            "Simulated email sent: order {OrderNumber} confirmed for customer {CustomerId} - total {TotalAmount} {Currency} across {ItemCount} item(s).",
            message.OrderNumber, message.CustomerId, message.TotalAmount, message.Currency, message.Items.Count);

        var payload = JsonSerializer.Serialize(message);
        var auditLog = AuditLog.Create(nameof(OrderCreatedIntegrationEvent), payload);

        _context.AuditLogs.Add(auditLog);
        await _context.SaveChangesAsync(context.CancellationToken);

        _logger.LogInformation("Audit log written for order {OrderNumber}", message.OrderNumber);
    }
}
