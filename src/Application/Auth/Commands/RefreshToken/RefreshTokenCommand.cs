using CleanArchitecture.Application.Auth.Dtos;
using CleanArchitecture.Domain.Common;
using MediatR;

namespace CleanArchitecture.Application.Auth.Commands.RefreshToken;

public class RefreshTokenCommand : IRequest<Result<AuthResultDto>>
{
    public string RefreshToken { get; set; } = string.Empty;

    public RefreshTokenCommand(string refreshToken)
    {
        RefreshToken = refreshToken;
    }
}
