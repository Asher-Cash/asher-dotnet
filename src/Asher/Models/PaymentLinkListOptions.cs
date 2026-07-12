namespace Asher.Models;

/// <summary>Query parameters for <see cref="Services.PaymentLinkService.ListAsync"/>.</summary>
public sealed record PaymentLinkListOptions
{
    /// <summary>1-indexed. Defaults to 1 server-side.</summary>
    public int? Page { get; init; }

    /// <summary>Defaults to 20 server-side; server clamps anything outside [1,100].</summary>
    public int? Limit { get; init; }
}
