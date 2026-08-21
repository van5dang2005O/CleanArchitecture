namespace CleanArchitecture.Application.Common.Interfaces;

/// <summary>
/// Issues short-lived JWT access tokens and manages opaque refresh tokens stored in
/// Redis, supporting revocation and rotation on every refresh.
/// </summary>
public interface IJwtTokenService
{
    string GenerateAccessToken(Guid userId, string username, IEnumerable<string> roles, IEnumerable<string> permissions);

    /// <summary>Creates a new opaque refresh token and stores it in Redis against the user, with a 7-day TTL.</summary>
    Task<string> GenerateAndStoreRefreshTokenAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Returns the owning user id if the refresh token exists and has not been revoked/expired.</summary>
    Task<Guid?> ValidateRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default);

    /// <summary>Revokes a single refresh token (used on rotation and explicit logout).</summary>
    Task RevokeRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default);

    /// <summary>Revokes every refresh token issued to the user (used on password change / "logout everywhere").</summary>
    Task RevokeAllRefreshTokensForUserAsync(Guid userId, CancellationToken cancellationToken = default);
}
