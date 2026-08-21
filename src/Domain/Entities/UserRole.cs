using CleanArchitecture.Domain.Common;

namespace CleanArchitecture.Domain.Entities;

public class UserRole : BaseEntity
{
    public Guid UserId { get; private set; }
    public Guid RoleId { get; private set; }

    private UserRole()
    {
    }

    internal static UserRole Create(Guid userId, Guid roleId)
        => new()
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            RoleId = roleId
        };
}
