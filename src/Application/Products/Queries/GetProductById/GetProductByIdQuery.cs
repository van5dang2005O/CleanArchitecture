using CleanArchitecture.Application.Products.Dtos;
using MediatR;

namespace CleanArchitecture.Application.Products.Queries.GetProductById;

public class GetProductByIdQuery : IRequest<ProductDto>
{
    public Guid Id { get; set; }

    public GetProductByIdQuery(Guid id)
    {
        Id = id;
    }
}
