using CleanArchitecture.Application.Auth.Common;
using CleanArchitecture.Application.Auth.Dtos;
using CleanArchitecture.Application.Common.Auth;
using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Domain.Common;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace CleanArchitecture.Application.Auth.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<AuthResultDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly UserClaimsResolver _claimsResolver;
    private readonly JwtSettings _jwtSettings;

    public LoginCommandHandler(
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService,
        UserClaimsResolver claimsResolver,
        JwtSettings jwtSettings)
    {
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
        _claimsResolver = claimsResolver;
        _jwtSettings = jwtSettings;
    }

    public async Task<Result<AuthResultDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.Query()
            .Include(u => u.UserRoles)
            .FirstOrDefaultAsync(u => u.Username == request.Username, cancellationToken);

        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
            return Result<AuthResultDto>.Failure("Invalid username or password.");

        if (!user.IsActive)
            return Result<AuthResultDto>.Failure("This account has been deactivated.");

        var (roles, permissions) = await _claimsResolver.ResolveAsync(user, cancellationToken);

        var accessToken = _jwtTokenService.GenerateAccessToken(user.Id, user.Username, roles, permissions);
        var refreshToken = await _jwtTokenService.GenerateAndStoreRefreshTokenAsync(user.Id, cancellationToken);

        return Result<AuthResultDto>.Success(new AuthResultDto
        {
            UserId = user.Id,
            Username = user.Username,
            Email = user.Email.Value,
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresInSeconds = _jwtSettings.AccessTokenExpirationMinutes * 60,
            Roles = roles.ToList()
        });
    }
}
