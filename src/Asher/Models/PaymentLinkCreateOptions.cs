using System.Text.Json.Serialization;

namespace Asher.Models;

/// <summary>Request body for <see cref="Services.PaymentLinkService.CreateAsync"/>.</summary>
public sealed record PaymentLinkCreateOptions
{
    /// <summary>Required.</summary>
    [JsonPropertyName("title")]
    public required string Title { get; init; }

    /// <summary>Nullable — omit for a merchant-sets-amount-at-checkout link.</summary>
    [JsonPropertyName("amount")]
    public double? Amount { get; init; }

    [JsonPropertyName("asset_id")]
    public string? AssetId { get; init; }

    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    /// <summary>ISO datetime.</summary>
    [JsonPropertyName("expires_at")]
    public DateTimeOffset? ExpiresAt { get; init; }

    [JsonPropertyName("min_amount")]
    public double? MinAmount { get; init; }

    [JsonPropertyName("max_amount")]
    public double? MaxAmount { get; init; }

    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>Overrides the account default redirect URL if set.</summary>
    [JsonPropertyName("redirect_url")]
    public string? RedirectUrl { get; init; }

    [JsonPropertyName("is_fixed_amount")]
    public bool? IsFixedAmount { get; init; }

    [JsonPropertyName("is_single_use")]
    public bool? IsSingleUse { get; init; }

    [JsonPropertyName("is_recurring")]
    public bool? IsRecurring { get; init; }

    /// <summary>
    /// Which of your products to show at checkout. Omit to use your default product.
    /// </summary>
    [JsonPropertyName("product_id")]
    public long? ProductId { get; init; }
}
