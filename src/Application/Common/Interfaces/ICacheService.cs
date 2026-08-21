namespace CleanArchitecture.Application.Common.Interfaces;

/// <summary>
/// Cache-aside abstraction backed by Redis (StackExchange.Redis via IDistributedCache).
/// Keys follow the "{feature}:{operation}:{args-hash}" convention defined per feature
/// in each query handler; see CacheKeys for shared prefixes.
/// </summary>
public interface ICacheService
{
    Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default);

    Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default);

    Task RemoveAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes every key sharing the given prefix, used to invalidate a whole
    /// feature's cached reads after a write (e.g. "products:" after any Product command).
    /// </summary>
    Task RemoveByPrefixAsync(string prefix, CancellationToken cancellationToken = default);
}
