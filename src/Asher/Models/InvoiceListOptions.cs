namespace Asher.Models;

/// <summary>Query parameters for <see cref="Services.InvoiceService.ListAsync"/>.</summary>
public sealed record InvoiceListOptions
{
    /// <summary>1-indexed. Defaults to 1 server-side.</summary>
    public int? Page { get; init; }

    /// <summary>Defaults to 20 server-side; server clamps anything outside [1,100].</summary>
    public int? Limit { get; init; }

    /// <summary>Optional, exact-match invoice status filter (e.g. "DRAFT", "SENT", "PAID").</summary>
    public string? Status { get; init; }
}
