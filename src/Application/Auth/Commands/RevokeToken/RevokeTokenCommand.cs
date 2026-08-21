using CleanArchitecture.Domain.Common;
using MediatR;

namespace CleanArchitecture.Application.Auth.Commands.RevokeToken;

/// <summary>Logs the caller out by revoking a single refresh token (e.g. "logout").</summary>
public class RevokeTokenCommand : IRequest<Result>
{
    public string RefreshToken { get; set; } = string.Empty;

    public RevokeTokenCommand(string refreshToken)
    {
        RefreshToken = refreshToken;
    }
}
