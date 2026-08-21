using CleanArchitecture.Application.Orders.Dtos;
using MediatR;

namespace CleanArchitecture.Application.Orders.Queries.GetOrderById;

public class GetOrderByIdQuery : IRequest<OrderDto>
{
    public Guid Id { get; set; }

    public GetOrderByIdQuery(Guid id)
    {
        Id = id;
    }
}
