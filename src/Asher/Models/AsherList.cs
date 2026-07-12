namespace Asher.Models;

/// <summary>One page of a list endpoint's results, plus the grand total matching the query.</summary>
/// <typeparam name="T">The resource type contained in <see cref="Data"/>.</typeparam>
public sealed record AsherList<T>
{
    /// <summary>The items on this page.</summary>
    public required IReadOnlyList<T> Data { get; init; }

    /// <summary>The total number of items matching the query across all pages (not just this page).</summary>
    public required int Total { get; init; }
}
