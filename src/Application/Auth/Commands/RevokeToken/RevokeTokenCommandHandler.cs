using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Domain.Common;
using MediatR;

namespace CleanArchitecture.Application.Auth.Commands.RevokeToken;

public class RevokeTokenCommandHandler : IRequestHandler<RevokeTokenCommand, Result>
{
    private readonly IJwtTokenService _jwtTokenService;

    public RevokeTokenCommandHandler(IJwtTokenService jwtTokenService)
    {
        _jwtTokenService = jwtTokenService;
    }

    public async Task<Result> Handle(RevokeTokenCommand request, CancellationToken cancellationToken)
    {
        await _jwtTokenService.RevokeRefreshTokenAsync(request.RefreshToken, cancellationToken);
        return Result.Success();
    }
}
