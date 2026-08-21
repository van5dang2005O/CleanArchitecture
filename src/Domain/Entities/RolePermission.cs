using CleanArchitecture.Domain.Common;

namespace CleanArchitecture.Domain.Entities;

public class RolePermission : BaseEntity
{
    public Guid RoleId { get; private set; }
    public Guid PermissionId { get; private set; }

    private RolePermission()
    {
    }

    internal static RolePermission Create(Guid roleId, Guid permissionId)
        => new()
        {
            Id = Guid.NewGuid(),
            RoleId = roleId,
            PermissionId = permissionId
        };
}
