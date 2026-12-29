using System.Text.Json;
using System.Text.Json.Serialization;

namespace Asher.Models;

/// <summary>
/// A verified webhook event, as returned by <see cref="Asher.Webhook.ConstructEvent"/>.
/// </summary>
public sealed record Event
{
    [JsonPropertyName("id")]
    public string Id { get; init; } = string.Empty;

    /// <summary>
    /// One of "payment.succeeded", "payment.failed", "invoice.paid", "ping" — treated
    /// as an open string rather than a closed enum since the server may add new types.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = string.Empty;

    /// <summary>Unix timestamp (seconds) of when the event was created.</summary>
    [JsonPropertyName("created")]
    public long Created { get; init; }

    /// <summary>
    /// True for real payments, false for test mode.
    /// </summary>
    [JsonPropertyName("livemode")]
    public bool Livemode { get; init; }

    /// <summary>
    /// Event payload — shape varies by <see cref="Type"/>. Deserialize via
    /// <see cref="GetData{T}"/>, or read raw via <see cref="EventData"/> helpers for the
    /// known payment/invoice shape.
    /// </summary>
    [JsonPropertyName("data")]
    public JsonElement Data { get; init; }

    /// <summary>Deserializes <see cref="Data"/> into a specific type, e.g. <see cref="EventData"/>.</summary>
    public T? GetData<T>() => Data.Deserialize<T>(Internal.AsherJsonOptions.Default);
}

/// <summary>
/// The typed <c>data</c> payload shape for "payment.succeeded", "payment.failed",
/// and "invoice.paid" events. For "ping" events, use <see cref="Event.GetData{T}"/>
/// with <see cref="PingEventData"/> instead.
/// </summary>
public sealed record EventData
{
    [JsonPropertyName("transaction_id")]
    public long? TransactionId { get; init; }

    [JsonPropertyName("status")]
    public string? Status { get; init; }

    [JsonPropertyName("amount")]
    public double? Amount { get; init; }

    /// <summary>
    /// What actually arrived, in the crypto asset. Can differ from <see cref="Amount"/>.
    /// </summary>
    [JsonPropertyName("received_amount")]
    public double? ReceivedAmount { get; init; }

    /// <summary>
    /// How much more than <see cref="Amount"/> arrived; 0 if none.
    /// </summary>
    [JsonPropertyName("surplus_amount")]
    public double? SurplusAmount { get; init; }

    [JsonPropertyName("amount_usd")]
    public double? AmountUsd { get; init; }

    [JsonPropertyName("local_amount")]
    public double? LocalAmount { get; init; }

    [JsonPropertyName("local_currency")]
    public string? LocalCurrency { get; init; }

    [JsonPropertyName("asset_symbol")]
    public string? AssetSymbol { get; init; }

    [JsonPropertyName("network")]
    public string? Network { get; init; }

    [JsonPropertyName("tx_hash")]
    public string? TxHash { get; init; }

    [JsonPropertyName("customer_email")]
    public string? CustomerEmail { get; init; }

    [JsonPropertyName("payment_link_id")]
    public long? PaymentLinkId { get; init; }

    [JsonPropertyName("invoice_id")]
    public long? InvoiceId { get; init; }

    [JsonPropertyName("invoice_number")]
    public string? InvoiceNumber { get; init; }

    [JsonPropertyName("created_at")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// Fee and VAT breakdown. Null on older payments.
    /// </summary>
    [JsonPropertyName("fees")]
    public FeeBreakdown? Fees { get; init; }
}

/// <summary>The <c>data</c> payload shape for "ping" test events.</summary>
public sealed record PingEventData
{
    [JsonPropertyName("message")]
    public string Message { get; init; } = string.Empty;
}
