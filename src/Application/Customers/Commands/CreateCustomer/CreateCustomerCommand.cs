using CleanArchitecture.Application.Customers.Dtos;
using CleanArchitecture.Domain.Common;
using MediatR;

namespace CleanArchitecture.Application.Customers.Commands.CreateCustomer;

public class CreateCustomerCommand : IRequest<Result<CustomerDto>>
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }
}
