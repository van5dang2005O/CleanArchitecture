namespace CleanArchitecture.Application.Common.Caching;

/// <summary>
/// Central place for cache key prefixes/builders so every feature follows the same
/// "{feature}:{operation}:{args}" convention and invalidation stays consistent.
/// </summary>
public static class CacheKeys
{
    public static class Products
    {
        public const string Prefix = "products";

        public static string List(int pageNumber, int pageSize, string? sortBy, bool sortDescending, string? searchTerm)
            => $"{Prefix}:list:{pageNumber}:{pageSize}:{sortBy ?? "none"}:{sortDescending}:{searchTerm ?? "none"}";

        public static string ById(Guid id) => $"{Prefix}:by-id:{id}";
    }

    public static class Customers
    {
        public const string Prefix = "customers";

        public static string List(int pageNumber, int pageSize, string? sortBy, bool sortDescending, string? searchTerm)
            => $"{Prefix}:list:{pageNumber}:{pageSize}:{sortBy ?? "none"}:{sortDescending}:{searchTerm ?? "none"}";

        public static string ById(Guid id) => $"{Prefix}:by-id:{id}";
    }

    public static class Orders
    {
        public const string Prefix = "orders";

        public static string List(int pageNumber, int pageSize, string? sortBy, bool sortDescending, string? searchTerm, Guid? customerId)
            => $"{Prefix}:list:{pageNumber}:{pageSize}:{sortBy ?? "none"}:{sortDescending}:{searchTerm ?? "none"}:{customerId?.ToString() ?? "any"}";

        public static string ById(Guid id) => $"{Prefix}:by-id:{id}";
    }
}
