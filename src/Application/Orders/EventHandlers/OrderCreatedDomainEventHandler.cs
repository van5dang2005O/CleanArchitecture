using CleanArchitecture.Application.Common.Events;
using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Application.Orders.IntegrationEvents;
using CleanArchitecture.Domain.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CleanArchitecture.Application.Orders.EventHandlers;

/// <summary>
/// Translates the in-process OrderCreatedDomainEvent into the OrderCreatedIntegrationEvent
/// and publishes it to RabbitMQ. Runs after UnitOfWork.SaveChangesAsync, so the order and
/// its items are already committed and can be re-read in full.
/// </summary>
public class OrderCreatedDomainEventHandler : INotificationHandler<DomainEventNotification<OrderCreatedDomainEvent>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMessagePublisher _publisher;
    private readonly ILogger<OrderCreatedDomainEventHandler> _logger;

    public OrderCreatedDomainEventHandler(IUnitOfWork unitOfWork, IMessagePublisher publisher, ILogger<OrderCreatedDomainEventHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _publisher = publisher;
        _logger = logger;
    }

    public async Task Handle(DomainEventNotification<OrderCreatedDomainEvent> notification, CancellationToken cancellationToken)
    {
        var domainEvent = notification.DomainEvent;

        var order = await _unitOfWork.Orders.GetByIdAsync(domainEvent.OrderId, cancellationToken);
        if (order is null)
        {
            _logger.LogWarning("Order {OrderId} not found while publishing OrderCreatedIntegrationEvent", domainEvent.OrderId);
            return;
        }

        var integrationEvent = new OrderCreatedIntegrationEvent
        {
            OrderId = order.Id,
            CustomerId = order.CustomerId,
            OrderNumber = order.OrderNumber,
            TotalAmount = order.TotalAmount.Amount,
            Currency = order.TotalAmount.Currency,
            OrderDate = order.OrderDate,
            Items = order.Items.Select(i => new OrderCreatedIntegrationEventItem
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice.Amount
            }).ToList()
        };

        await _publisher.PublishAsync(integrationEvent, cancellationToken);

        _logger.LogInformation("Published OrderCreatedIntegrationEvent for order {OrderNumber}", order.OrderNumber);
    }
}
