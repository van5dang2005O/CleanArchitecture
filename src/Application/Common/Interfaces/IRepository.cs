using System.Linq.Expressions;

namespace CleanArchitecture.Application.Common.Interfaces;

/// <summary>
/// Generic persistence-ignorant repository over an aggregate type.
/// Implemented in Infrastructure against EF Core; never calls SaveChanges itself -
/// commits are always explicit through <see cref="IUnitOfWork"/>.
/// </summary>
public interface IRepository<TEntity> where TEntity : class
{
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);

    Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns a composable, read-only queryable for building paged/sorted/filtered projections.
    /// </summary>
    IQueryable<TEntity> Query();

    void Add(TEntity entity);

    void Update(TEntity entity);

    void Remove(TEntity entity);
}
