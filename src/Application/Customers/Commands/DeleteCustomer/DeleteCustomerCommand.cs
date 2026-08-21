using CleanArchitecture.Domain.Common;
using MediatR;

namespace CleanArchitecture.Application.Customers.Commands.DeleteCustomer;

public class DeleteCustomerCommand : IRequest<Result>
{
    public Guid Id { get; set; }

    public DeleteCustomerCommand(Guid id)
    {
        Id = id;
    }
}
