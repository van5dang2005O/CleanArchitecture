using CleanArchitecture.Application.Customers.Dtos;
using MediatR;

namespace CleanArchitecture.Application.Customers.Queries.GetCustomerById;

public class GetCustomerByIdQuery : IRequest<CustomerDto>
{
    public Guid Id { get; set; }

    public GetCustomerByIdQuery(Guid id)
    {
        Id = id;
    }
}
