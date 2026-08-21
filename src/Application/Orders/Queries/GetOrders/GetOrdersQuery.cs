using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Application.Orders.Dtos;
using CleanArchitecture.Domain.Enums;
using MediatR;

namespace CleanArchitecture.Application.Orders.Queries.GetOrders;

/// <summary>SortBy accepts: ordernumber, total, orderdate (defaults to orderdate).</summary>
public class GetOrdersQuery : PagedRequest, IRequest<PaginatedList<OrderDto>>
{
    public Guid? CustomerId { get; set; }
    public OrderStatus? Status { get; set; }
}
