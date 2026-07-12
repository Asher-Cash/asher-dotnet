using System.Text.Json.Serialization;

namespace Asher.Models;

/// <summary>Request body for <see cref="Services.CustomerService.CreateAsync"/>.</summary>
public sealed record CustomerCreateOptions
{
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>Required.</summary>
    [JsonPropertyName("email")]
    public required string Email { get; init; }

    [JsonPropertyName("phone")]
    public string? Phone { get; init; }

    [JsonPropertyName("notes")]
    public string? Notes { get; init; }
}
