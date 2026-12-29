using System.Text.Json.Serialization;

namespace Asher.Models;

/// <summary>
/// Request body shared by <see cref="Services.InvoiceService.CreateAsync"/> and
/// <see cref="Services.InvoiceService.UpdateAsync"/> (identical shape per the API).
/// </summary>
public sealed record InvoiceCreateOptions
{
    [JsonPropertyName("notes")]
    public string? Notes { get; init; }

    /// <summary>Required.</summary>
    [JsonPropertyName("amount")]
    public required double Amount { get; init; }

    /// <summary>ISO date.</summary>
    [JsonPropertyName("due_date")]
    public DateTimeOffset? DueDate { get; init; }

    [JsonPropertyName("asset_id")]
    public string? AssetId { get; init; }

    /// <summary>Required.</summary>
    [JsonPropertyName("customer_name")]
    public required string CustomerName { get; init; }

    [JsonPropertyName("customer_email")]
    public string? CustomerEmail { get; init; }

    /// <summary>
    /// Optional. Amounts are always in your account's currency (e.g. NGN); if sent, this must match it.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    /// <summary>
    /// Which of your products to show at checkout. Omit on create to use your default product, or on
    /// update to keep the current one; 0 on update goes back to the default.
    /// </summary>
    [JsonPropertyName("product_id")]
    public long? ProductId { get; init; }
}
