using CleanArchitecture.Application.Auth.Dtos;
using CleanArchitecture.Domain.Common;
using MediatR;

namespace CleanArchitecture.Application.Auth.Commands.Register;

public class RegisterCommand : IRequest<Result<AuthResultDto>>
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
