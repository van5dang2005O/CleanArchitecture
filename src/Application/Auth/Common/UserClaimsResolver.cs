using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Application.Auth.Common;

/// <summary>
/// Resolves the effective role and permission names for a user, following
/// User -> UserRole -> Role -> RolePermission -> Permission, for embedding in JWT claims.
/// </summary>
public class UserClaimsResolver
{
    private readonly IUnitOfWork _unitOfWork;

    public UserClaimsResolver(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<(IReadOnlyCollection<string> Roles, IReadOnlyCollection<string> Permissions)> ResolveAsync(
        User user, CancellationToken cancellationToken)
    {
        var roleIds = user.UserRoles.Select(ur => ur.RoleId).ToList();
        if (roleIds.Count == 0)
            return (Array.Empty<string>(), Array.Empty<string>());

        var roles = await _unitOfWork.Roles.Query()
            .Where(r => roleIds.Contains(r.Id))
            .Include(r => r.RolePermissions)
            .ToListAsync(cancellationToken);

        var roleNames = roles.Select(r => r.Name).ToList();

        var permissionIds = roles
            .SelectMany(r => r.RolePermissions.Select(rp => rp.PermissionId))
            .Distinct()
            .ToList();

        var permissionNames = permissionIds.Count == 0
            ? new List<string>()
            : await _unitOfWork.Permissions.Query()
                .Where(p => permissionIds.Contains(p.Id))
                .Select(p => p.Name)
                .ToListAsync(cancellationToken);

        return (roleNames, permissionNames);
    }
}
