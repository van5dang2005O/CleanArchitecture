namespace CleanArchitecture.Application.Common.Caching;

/// <summary>
/// Bound from configuration section "Cache". TTLs are expressed in seconds so they are
/// easy to override per-environment via appsettings or environment variables.
/// </summary>
public class CacheSettings
{
    public const string SectionName = "Cache";

    public int DefaultTtlSeconds { get; set; } = 300;
    public int ProductsTtlSeconds { get; set; } = 300;
    public int CustomersTtlSeconds { get; set; } = 300;
    public int OrdersTtlSeconds { get; set; } = 120;

    public TimeSpan DefaultTtl => TimeSpan.FromSeconds(DefaultTtlSeconds);
    public TimeSpan ProductsTtl => TimeSpan.FromSeconds(ProductsTtlSeconds);
    public TimeSpan CustomersTtl => TimeSpan.FromSeconds(CustomersTtlSeconds);
    public TimeSpan OrdersTtl => TimeSpan.FromSeconds(OrdersTtlSeconds);
}
