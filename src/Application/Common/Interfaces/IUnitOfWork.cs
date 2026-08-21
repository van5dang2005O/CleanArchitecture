using CleanArchitecture.Domain.Entities;

namespace CleanArchitecture.Application.Common.Interfaces;

/// <summary>
/// Wraps one or more repositories behind a single, explicit commit boundary.
/// Handlers must call <see cref="SaveChangesAsync"/> exactly once, after all
/// repository mutations for the use case have been queued.
/// </summary>
public interface IUnitOfWork
{
    IRepository<Product> Products { get; }
    IRepository<Customer> Customers { get; }
    IRepository<Order> Orders { get; }
    IRepository<User> Users { get; }
    IRepository<Role> Roles { get; }
    IRepository<Permission> Permissions { get; }

    /// <summary>
    /// Persists all pending changes in a single transaction and dispatches any
    /// domain events raised by tracked aggregates.
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
