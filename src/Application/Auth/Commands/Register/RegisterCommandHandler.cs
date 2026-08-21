using CleanArchitecture.Application.Auth.Common;
using CleanArchitecture.Application.Auth.Dtos;
using CleanArchitecture.Application.Common.Auth;
using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Domain.Common;
using CleanArchitecture.Domain.Constants;
using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Domain.ValueObjects;
using MediatR;

namespace CleanArchitecture.Application.Auth.Commands.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<AuthResultDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly UserClaimsResolver _claimsResolver;
    private readonly JwtSettings _jwtSettings;

    public RegisterCommandHandler(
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

    public async Task<Result<AuthResultDto>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var email = Email.Create(request.Email);

        var usernameTaken = await _unitOfWork.Users.AnyAsync(u => u.Username == request.Username, cancellationToken);
        if (usernameTaken)
            return Result<AuthResultDto>.Failure($"Username '{request.Username}' is already taken.");

        var emailTaken = await _unitOfWork.Users.AnyAsync(u => u.Email.Value == email.Value, cancellationToken);
        if (emailTaken)
            return Result<AuthResultDto>.Failure($"Email '{email}' is already registered.");

        var passwordHash = _passwordHasher.Hash(request.Password);
        var user = User.Create(request.Username, email, passwordHash);

        var defaultRole = await _unitOfWork.Roles.FirstOrDefaultAsync(r => r.Name == Roles.Customer, cancellationToken);
        if (defaultRole is not null)
            user.AssignRole(defaultRole.Id);

        _unitOfWork.Users.Add(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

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
