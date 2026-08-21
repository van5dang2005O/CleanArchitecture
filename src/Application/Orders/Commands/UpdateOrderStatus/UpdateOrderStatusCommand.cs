using CleanArchitecture.Application.Orders.Dtos;
using CleanArchitecture.Domain.Common;
using CleanArchitecture.Domain.Enums;
using MediatR;

namespace CleanArchitecture.Application.Orders.Commands.UpdateOrderStatus;

public class UpdateOrderStatusCommand : IRequest<Result<OrderDto>>
{
    public Guid Id { get; set; }
    public OrderStatus NewStatus { get; set; }

    public UpdateOrderStatusCommand(Guid id, OrderStatus newStatus)
    {
        Id = id;
        NewStatus = newStatus;
    }
}
