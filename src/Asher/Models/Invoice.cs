using System.Text.Json.Serialization;

namespace Asher.Models;

/// <summary>An invoice sent to a named customer for a fixed amount, payable in stablecoin.</summary>
public sealed record Invoice
{
    [JsonPropertyName("id")]
    public long Id { get; init; }

    [JsonPropertyName("notes")]
    public string? Notes { get; init; }

    [JsonPropertyName("amount")]
    public double Amount { get; init; }

    [JsonPropertyName("currency")]
    public string Currency { get; init; } = string.Empty;

    /// <summary>
    /// One of DRAFT, SENT, PAID, ... Treated as an open string enum since the
    /// server may add new statuses without notice.
    /// </summary>
    [JsonPropertyName("status")]
    public string Status { get; init; } = string.Empty;

    [JsonPropertyName("due_date")]
    public DateTimeOffset? DueDate { get; init; }

    [JsonPropertyName("asset_id")]
    public string? AssetId { get; init; }

    [JsonPropertyName("asset_symbol")]
    public string? AssetSymbol { get; init; }

    [JsonPropertyName("network")]
    public string? Network { get; init; }

    [JsonPropertyName("deposit_address")]
    public string? DepositAddress { get; init; }

    [JsonPropertyName("customer_name")]
    public string CustomerName { get; init; } = string.Empty;

    [JsonPropertyName("invoice_number")]
    public string InvoiceNumber { get; init; } = string.Empty;

    [JsonPropertyName("customer_email")]
    public string? CustomerEmail { get; init; }

    [JsonPropertyName("business_name")]
    public string BusinessName { get; init; } = string.Empty;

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
