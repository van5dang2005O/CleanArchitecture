using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Application.Products.Dtos;
using MediatR;

namespace CleanArchitecture.Application.Products.Queries.GetProducts;

/// <summary>SortBy accepts: name, price, stock, createdat (defaults to createdat).</summary>
public class GetProductsQuery : PagedRequest, IRequest<PaginatedList<ProductDto>>
{
    public bool? IsActive { get; set; }
}
