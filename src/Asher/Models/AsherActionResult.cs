using System.Text.Json.Serialization;

namespace Asher.Models;

/// <summary>
/// Result of an action endpoint that returns only <c>{status, message}</c> with no
/// resource payload (e.g. deactivating a payment link, sending an invoice).
/// </summary>
public sealed record AsherActionResult
{
    [JsonPropertyName("status")]
    public bool Status { get; init; }

    [JsonPropertyName("message")]
    public string Message { get; init; } = string.Empty;
}
