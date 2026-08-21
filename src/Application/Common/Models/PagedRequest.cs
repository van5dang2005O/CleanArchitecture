namespace CleanArchitecture.Application.Common.Models;

/// <summary>
/// Shared paging/sorting/filtering parameters for list queries.
/// </summary>
public abstract class PagedRequest
{
    private int _pageNumber = 1;
    private int _pageSize = 20;

    public int PageNumber
    {
        get => _pageNumber;
        set => _pageNumber = value < 1 ? 1 : value;
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value is < 1 or > 200 ? 20 : value;
    }

    /// <summary>Property name to sort by (case-insensitive). Feature queries whitelist allowed values.</summary>
    public string? SortBy { get; set; }

    /// <summary>True for descending order, false (default) for ascending.</summary>
    public bool SortDescending { get; set; }

    /// <summary>Free-text search term applied to the feature's searchable fields.</summary>
    public string? SearchTerm { get; set; }
}
