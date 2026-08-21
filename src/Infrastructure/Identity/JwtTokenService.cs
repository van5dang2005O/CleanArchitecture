using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using CleanArchitecture.Application.Common.Auth;
using CleanArchitecture.Application.Common.Interfaces;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;

namespace CleanArchitecture.Infrastructure.Identity;

/// <summary>
/// Issues HS256 access tokens and manages opaque refresh tokens in Redis.
/// Refresh tokens are stored both individually ("refresh-token:{token}" -> userId) and
/// indexed per user ("refresh-tokens-by-user:{userId}" -> set of tokens) so that a single
/// token can be revoked on rotation, or every token for a user can be revoked at once.
/// </summary>
public class JwtTokenService : IJwtTokenService
{
    private const string RefreshTokenPrefix = "refresh-token:";
    private const string UserTokensPrefix = "refresh-tokens-by-user:";

    private readonly JwtSettings _jwtSettings;
    private readonly IConnectionMultiplexer _redis;

    public JwtTokenService(JwtSettings jwtSettings, IConnectionMultiplexer redis)
    {
        _jwtSettings = jwtSettings;
        _redis = redis;
    }

    public string GenerateAccessToken(Guid userId, string username, IEnumerable<string> roles, IEnumerable<string> permissions)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(JwtRegisteredClaimNames.UniqueName, username),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
        claims.AddRange(permissions.Select(permission => new Claim("permission", permission)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public async Task<string> GenerateAndStoreRefreshTokenAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var database = _redis.GetDatabase();
        var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        var ttl = TimeSpan.FromDays(_jwtSettings.RefreshTokenExpirationDays);

        await database.StringSetAsync(RefreshTokenPrefix + refreshToken, userId.ToString(), ttl);
        await database.SetAddAsync(UserTokensPrefix + userId, refreshToken);
        await database.KeyExpireAsync(UserTokensPrefix + userId, ttl);

        return refreshToken;
    }

    public async Task<Guid?> ValidateRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        var database = _redis.GetDatabase();
        var value = await database.StringGetAsync(RefreshTokenPrefix + refreshToken);

        return value.HasValue && Guid.TryParse(value.ToString(), out var userId) ? userId : null;
    }

    public async Task RevokeRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        var database = _redis.GetDatabase();
        var value = await database.StringGetAsync(RefreshTokenPrefix + refreshToken);

        await database.KeyDeleteAsync(RefreshTokenPrefix + refreshToken);

        if (value.HasValue)
            await database.SetRemoveAsync(UserTokensPrefix + value, refreshToken);
    }

    public async Task RevokeAllRefreshTokensForUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var database = _redis.GetDatabase();
        var userTokensKey = UserTokensPrefix + userId;

        var tokens = await database.SetMembersAsync(userTokensKey);
        if (tokens.Length > 0)
        {
            var keys = tokens.Select(t => (RedisKey)(RefreshTokenPrefix + t)).ToArray();
            await database.KeyDeleteAsync(keys);
        }

        await database.KeyDeleteAsync(userTokensKey);
    }
}
