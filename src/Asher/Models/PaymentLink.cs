using System.Text.Json.Serialization;

namespace Asher.Models;

/// <summary>A shareable checkout link merchants can send to customers to collect a stablecoin payment.</summary>
public sealed record PaymentLink
{
    [JsonPropertyName("id")]
    public long Id { get; init; }

    [JsonPropertyName("slug")]
    public string Slug { get; init; } = string.Empty;

    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;

    [JsonPropertyName("amount")]
    public double? Amount { get; init; }

    [JsonPropertyName("asset_id")]
    public string? AssetId { get; init; }

    [JsonPropertyName("currency")]
    public string Currency { get; init; } = string.Empty;

    [JsonPropertyName("is_active")]
    public bool IsActive { get; init; }

    [JsonPropertyName("expires_at")]
    public DateTimeOffset? ExpiresAt { get; init; }

    [JsonPropertyName("min_amount")]
    public double? MinAmount { get; init; }

    [JsonPropertyName("max_amount")]
    public double? MaxAmount { get; init; }

    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("asset_symbol")]
    public string? AssetSymbol { get; init; }

    [JsonPropertyName("redirect_url")]
    public string? RedirectUrl { get; init; }

    [JsonPropertyName("payment_count")]
    public int PaymentCount { get; init; }

    [JsonPropertyName("is_fixed_amount")]
    public bool IsFixedAmount { get; init; }

    [JsonPropertyName("is_single_use")]
    public bool IsSingleUse { get; init; }

    [JsonPropertyName("is_recurring")]
    public bool IsRecurring { get; init; }

    /// <summary>Either <c>"dashboard"</c> or <c>"api"</c>.</summary>
    [JsonPropertyName("source")]
    public string Source { get; init; } = string.Empty;

    [JsonPropertyName("total_collected")]
    public double TotalCollected { get; init; }

    [JsonPropertyName("created_at")]
    public DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The product shown at checkout. Null means your account's default product.
    /// </summary>
    [JsonPropertyName("product_id")]
    public long? ProductId { get; init; }

    /// <summary>
    /// Name of the product shown at checkout.
    /// </summary>
    [JsonPropertyName("product_name")]
    public string? ProductName { get; init; }
}
