using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Application.Customers.Dtos;
using MediatR;

namespace CleanArchitecture.Application.Customers.Queries.GetCustomers;

/// <summary>SortBy accepts: name, email, createdat (defaults to createdat).</summary>
public class GetCustomersQuery : PagedRequest, IRequest<PaginatedList<CustomerDto>>
{
}
