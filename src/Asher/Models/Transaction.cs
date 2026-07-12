using System.Text.Json.Serialization;

namespace Asher.Models;

/// <summary>
/// A completed (or in-flight) payment. Read-only — transactions are produced by
/// the platform as payments settle, never created directly via the API.
/// </summary>
public sealed record Transaction
{
    [JsonPropertyName("id")]
    public long Id { get; init; }

    [JsonPropertyName("status")]
    public string Status { get; init; } = string.Empty;

    [JsonPropertyName("tx_hash")]
    public string? TxHash { get; init; }

    [JsonPropertyName("amount")]
    public double Amount { get; init; }

    [JsonPropertyName("asset_id")]
    public string? AssetId { get; init; }

    [JsonPropertyName("network")]
    public string? Network { get; init; }

    [JsonPropertyName("invoice_id")]
    public long? InvoiceId { get; init; }

    [JsonPropertyName("amount_usd")]
    public double? AmountUsd { get; init; }

    [JsonPropertyName("fee_amount")]
    public double FeeAmount { get; init; }

    [JsonPropertyName("customer_id")]
    public long? CustomerId { get; init; }

    /// <summary>Currently always null server-side — do not rely on this field.</summary>
    [JsonPropertyName("local_amount")]
    public double? LocalAmount { get; init; }

    [JsonPropertyName("fee_currency")]
    public string FeeCurrency { get; init; } = string.Empty;

    [JsonPropertyName("asset_symbol")]
    public string? AssetSymbol { get; init; }

    [JsonPropertyName("asset_network")]
    public string? AssetNetwork { get; init; }

    [JsonPropertyName("customer_email")]
    public string? CustomerEmail { get; init; }

    [JsonPropertyName("payment_link_id")]
    public long? PaymentLinkId { get; init; }

    [JsonPropertyName("local_currency")]
    public string LocalCurrency { get; init; } = string.Empty;

    [JsonPropertyName("sender_address")]
    public string? SenderAddress { get; init; }

    [JsonPropertyName("receiver_address")]
    public string? ReceiverAddress { get; init; }

    [JsonPropertyName("created_at")]
    public DateTimeOffset CreatedAt { get; init; }
}
