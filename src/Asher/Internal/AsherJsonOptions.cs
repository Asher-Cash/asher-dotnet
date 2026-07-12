using System.Text.Json;
using System.Text.Json.Serialization;

namespace Asher.Internal;

/// <summary>
/// Centralized <see cref="JsonSerializerOptions"/> used for all request/response
/// (de)serialization. Property names are mapped explicitly via
/// <see cref="JsonPropertyNameAttribute"/> on each model rather than relying on a
/// naming policy, so this exists mainly to configure shared behavior (nulls,
/// number leniency, etc.) consistently. ISO-8601 timestamps deserialize into
/// <see cref="DateTimeOffset"/> using System.Text.Json's built-in converter.
/// </summary>
internal static class AsherJsonOptions
{
    public static readonly JsonSerializerOptions Default = new()
    {
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
    };
}
