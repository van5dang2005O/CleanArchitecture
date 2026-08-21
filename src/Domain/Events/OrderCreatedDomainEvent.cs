using CleanArchitecture.Domain.Common;

namespace CleanArchitecture.Domain.Events;

public sealed class OrderCreatedDomainEvent : IDomainEvent
{
    public Guid OrderId { get; }
    public Guid CustomerId { get; }
    public string OrderNumber { get; }
    public DateTimeOffset OccurredOn { get; }

    public OrderCreatedDomainEvent(Guid orderId, Guid customerId, string orderNumber)
    {
        OrderId = orderId;
        CustomerId = customerId;
        OrderNumber = orderNumber;
        OccurredOn = DateTimeOffset.UtcNow;
    }
}
