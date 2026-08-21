using CleanArchitecture.Application.Orders.Dtos;
using CleanArchitecture.Domain.Common;
using MediatR;

namespace CleanArchitecture.Application.Orders.Commands.CancelOrder;

public class CancelOrderCommand : IRequest<Result<OrderDto>>
{
    public Guid Id { get; set; }

    public CancelOrderCommand(Guid id)
    {
        Id = id;
    }
}
