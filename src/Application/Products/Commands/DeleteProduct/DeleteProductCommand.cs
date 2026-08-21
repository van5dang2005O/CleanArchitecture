using CleanArchitecture.Domain.Common;
using MediatR;

namespace CleanArchitecture.Application.Products.Commands.DeleteProduct;

public class DeleteProductCommand : IRequest<Result>
{
    public Guid Id { get; set; }

    public DeleteProductCommand(Guid id)
    {
        Id = id;
    }
}
