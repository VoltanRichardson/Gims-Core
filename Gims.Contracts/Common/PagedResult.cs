namespace Gims.Contracts.Common;

public sealed class PagedResult<T>
{
    /// <summary>
    /// Current page number (1-based).
    /// </summary>
    public int Page { get; init; }

    /// <summary>
    /// Number of records per page.
    /// </summary>
    public int PageSize { get; init; }

    /// <summary>
    /// Total number of records matching the filter.
    /// </summary>
    public int TotalCount { get; init; }

    /// <summary>
    /// Total number of pages available.
    /// </summary>
    public int TotalPages { get; init; }

    /// <summary>
    /// The paginated items for this page.
    /// </summary>
    public IReadOnlyList<T> Items { get; init; } = Array.Empty<T>();

    /// <summary>
    /// Indicates if there is a next page.
    /// </summary>
    public bool HasNext => Page < TotalPages;

    /// <summary>
    /// Indicates if there is a previous page.
    /// </summary>
    public bool HasPrevious => Page > 1;
}