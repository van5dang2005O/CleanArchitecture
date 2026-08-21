using CleanArchitecture.Domain.Common;
using CleanArchitecture.Domain.Exceptions;

namespace CleanArchitecture.Domain.Entities;

/// <summary>
/// A fine-grained permission, e.g. "products.read", "orders.write".
/// </summary>
public class Permission : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    private Permission()
    {
    }

    public static Permission Create(string name, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Permission name is required.");

        return new Permission
        {
            Id = Guid.NewGuid(),
            Name = name.Trim().ToLowerInvariant(),
            Description = description
        };
    }
}
