using CleanArchitecture.Application.Auth.Common;
using CleanArchitecture.Application.Auth.Dtos;
using CleanArchitecture.Application.Common.Auth;
using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Domain.Common;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace CleanArchitecture.Application.Auth.Commands.RefreshToken;

/// <summary>
/// Rotates a refresh token: the presented token is validated then immediately revoked,
/// and a brand new access/refresh pair is issued, so a leaked refresh token can only
/// ever be replayed once before the rotation invalidates it.
/// </summary>
public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, Result<AuthResultDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly UserClaimsResolver _claimsResolver;
    private readonly JwtSettings _jwtSettings;

    public RefreshTokenCommandHandler(
        IUnitOfWork unitOfWork,
        IJwtTokenService jwtTokenService,
        UserClaimsResolver claimsResolver,
        JwtSettings jwtSettings)
    {
        _unitOfWork = unitOfWork;
        _jwtTokenService = jwtTokenService;
        _claimsResolver = claimsResolver;
        _jwtSettings = jwtSettings;
    }

    public async Task<Result<AuthResultDto>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var userId = await _jwtTokenService.ValidateRefreshTokenAsync(request.RefreshToken, cancellationToken);
        if (userId is null)
            return Result<AuthResultDto>.Failure("Invalid or expired refresh token.");

        var user = await _unitOfWork.Users.Query()
            .Include(u => u.UserRoles)
            .FirstOrDefaultAsync(u => u.Id == userId.Value, cancellationToken);

        if (user is null || !user.IsActive)
            return Result<AuthResultDto>.Failure("This account is no longer available.");

        await _jwtTokenService.RevokeRefreshTokenAsync(request.RefreshToken, cancellationToken);

        var (roles, permissions) = await _claimsResolver.ResolveAsync(user, cancellationToken);

        var accessToken = _jwtTokenService.GenerateAccessToken(user.Id, user.Username, roles, permissions);
        var newRefreshToken = await _jwtTokenService.GenerateAndStoreRefreshTokenAsync(user.Id, cancellationToken);

        return Result<AuthResultDto>.Success(new AuthResultDto
        {
            UserId = user.Id,
            Username = user.Username,
            Email = user.Email.Value,
            AccessToken = accessToken,
            RefreshToken = newRefreshToken,
            ExpiresInSeconds = _jwtSettings.AccessTokenExpirationMinutes * 60,
            Roles = roles.ToList()
        });
    }
}
