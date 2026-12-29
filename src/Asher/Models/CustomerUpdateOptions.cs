using System.Text.Json.Serialization;

namespace Asher.Models;

/// <summary>
/// Request body for <see cref="Services.CustomerService.UpdateAsync"/>.
/// Replaces a customer's details. Any property left null is cleared, so set
/// the current value of everything you want to keep.
/// </summary>
public sealed record CustomerUpdateOptions
{
    [JsonPropertyName("email")]
    public required string Email { get; init; }

    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonPropertyName("phone")]
    public string? Phone { get; init; }

    [JsonPropertyName("notes")]
    public string? Notes { get; init; }
}
