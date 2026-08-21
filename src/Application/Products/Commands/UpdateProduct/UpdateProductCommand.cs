using CleanArchitecture.Application.Products.Dtos;
using CleanArchitecture.Domain.Common;
using MediatR;

namespace CleanArchitecture.Application.Products.Commands.UpdateProduct;

public class UpdateProductCommand : IRequest<Result<ProductDto>>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string Currency { get; set; } = "VND";
}
