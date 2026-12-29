using System.Text.Json.Serialization;

namespace Asher.Models;

/// <summary>
/// Request body for <see cref="Services.PaymentLinkService.UpdateAsync"/>.
/// Replaces a payment link's details. Any property left null is cleared (a null
/// expiry removes it), so set the current value of everything you want to keep.
/// The one exception is the product: left null, the link keeps it; 0 goes back to
/// your default product. The amount, asset and currency can't be changed.
/// </summary>
public sealed record PaymentLinkUpdateOptions
{
    [JsonPropertyName("title")]
    public required string Title { get; init; }

    [JsonPropertyName("expires_at")]
    public DateTimeOffset? ExpiresAt { get; init; }

    [JsonPropertyName("min_amount")]
    public double? MinAmount { get; init; }

    [JsonPropertyName("max_amount")]
    public double? MaxAmount { get; init; }

    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("redirect_url")]
    public string? RedirectUrl { get; init; }

    [JsonPropertyName("product_id")]
    public long? ProductId { get; init; }
}
