using System.Text.Json.Serialization;

namespace Asher.Models;

/// <summary>A customer record, aggregated automatically from payments and optionally created directly.</summary>
public sealed record Customer
{
    [JsonPropertyName("id")]
    public long Id { get; init; }

    [JsonPropertyName("email")]
    public string Email { get; init; } = string.Empty;

    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonPropertyName("phone")]
    public string? Phone { get; init; }

    [JsonPropertyName("notes")]
    public string? Notes { get; init; }

    [JsonPropertyName("total_spent")]
    public double TotalSpent { get; init; }

    /// <summary>
    /// Total in your account's currency. Null when no payment has a local value.
    /// </summary>
    [JsonPropertyName("total_spent_local")]
    public double? TotalSpentLocal { get; init; }

    [JsonPropertyName("transaction_count")]
    public int TransactionCount { get; init; }

    [JsonPropertyName("last_transaction_at")]
    public DateTimeOffset? LastTransactionAt { get; init; }

    [JsonPropertyName("created_at")]
    public DateTimeOffset CreatedAt { get; init; }
}
