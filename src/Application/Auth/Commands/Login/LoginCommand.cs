using CleanArchitecture.Application.Auth.Dtos;
using CleanArchitecture.Domain.Common;
using MediatR;

namespace CleanArchitecture.Application.Auth.Commands.Login;

public class LoginCommand : IRequest<Result<AuthResultDto>>
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
