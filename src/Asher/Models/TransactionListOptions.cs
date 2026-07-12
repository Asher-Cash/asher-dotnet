namespace Asher.Models;

/// <summary>Query parameters for <see cref="Services.TransactionService.ListAsync"/>.</summary>
public sealed record TransactionListOptions
{
    /// <summary>1-indexed. Defaults to 1 server-side.</summary>
    public int? Page { get; init; }

    /// <summary>Defaults to 20 server-side; server clamps anything outside [1,100].</summary>
    public int? Limit { get; init; }

    public string? Status { get; init; }

    /// <summary>Free-text match against tx hash, customer, etc.</summary>
    public string? Search { get; init; }

    /// <summary>ISO date string.</summary>
    public string? DateFrom { get; init; }

    /// <summary>ISO date string.</summary>
    public string? DateTo { get; init; }
}

/// <summary>
/// Query parameters for <see cref="Services.TransactionService.ExportAsync"/> — the
/// same filters as <see cref="TransactionListOptions"/>, minus pagination (export
/// returns everything matching).
/// </summary>
public sealed record TransactionExportOptions
{
    public string? Status { get; init; }

    /// <summary>Free-text match against tx hash, customer, etc.</summary>
    public string? Search { get; init; }

    /// <summary>ISO date string.</summary>
    public string? DateFrom { get; init; }

    /// <summary>ISO date string.</summary>
    public string? DateTo { get; init; }
}
