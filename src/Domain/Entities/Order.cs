using CleanArchitecture.Domain.Common;
using CleanArchitecture.Domain.Enums;
using CleanArchitecture.Domain.Events;
using CleanArchitecture.Domain.ValueObjects;

namespace CleanArchitecture.Domain.Entities;

public class Order : AuditableEntity
{
    private readonly List<OrderItem> _items = new();

    public string OrderNumber { get; private set; } = string.Empty;
    public Guid CustomerId { get; private set; }
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;
    public DateTimeOffset OrderDate { get; private set; }
    public Money TotalAmount { get; private set; } = Money.Zero();

    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    private Order()
    {
    }

    public static Order Create(Guid customerId, string currency = "VND")
    {
        var order = new Order
        {
            Id = Guid.NewGuid(),
            OrderNumber = GenerateOrderNumber(),
            CustomerId = customerId,
            Status = OrderStatus.Pending,
            OrderDate = DateTimeOffset.UtcNow,
            TotalAmount = Money.Zero(currency)
        };

        order.AddDomainEvent(new OrderCreatedDomainEvent(order.Id, order.CustomerId, order.OrderNumber));

        return order;
    }

    public Result AddItem(Guid productId, string productName, Money unitPrice, int quantity)
    {
        if (Status != OrderStatus.Pending)
            return Result.Failure("Cannot modify items of an order that is not pending.");

        var existing = _items.FirstOrDefault(i => i.ProductId == productId);
        if (existing is not null)
        {
            existing.ChangeQuantity(existing.Quantity + quantity);
        }
        else
        {
            _items.Add(OrderItem.Create(Id, productId, productName, unitPrice, quantity));
        }

        RecalculateTotal();
        return Result.Success();
    }

    public Result RemoveItem(Guid productId)
    {
        if (Status != OrderStatus.Pending)
            return Result.Failure("Cannot modify items of an order that is not pending.");

        var existing = _items.FirstOrDefault(i => i.ProductId == productId);
        if (existing is null)
            return Result.Failure("Order item not found.");

        _items.Remove(existing);
        RecalculateTotal();
        return Result.Success();
    }

    public Result Confirm()
    {
        if (Status != OrderStatus.Pending)
            return Result.Failure("Only pending orders can be confirmed.");
        if (_items.Count == 0)
            return Result.Failure("Cannot confirm an order without items.");

        Status = OrderStatus.Confirmed;
        return Result.Success();
    }

    public Result UpdateStatus(OrderStatus newStatus)
    {
        if (Status is OrderStatus.Cancelled or OrderStatus.Delivered)
            return Result.Failure($"Cannot change status of an order that is already {Status}.");

        Status = newStatus;
        return Result.Success();
    }

    public Result Cancel()
    {
        if (Status is OrderStatus.Delivered or OrderStatus.Cancelled)
            return Result.Failure($"Cannot cancel an order that is already {Status}.");

        Status = OrderStatus.Cancelled;
        return Result.Success();
    }

    private void RecalculateTotal()
    {
        var total = Money.Zero(TotalAmount.Currency);
        foreach (var item in _items)
            total = total.Add(item.LineTotal);

        TotalAmount = total;
    }

    private static string GenerateOrderNumber()
        => $"ORD-{DateTimeOffset.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
}
