namespace Asher.Exceptions;

/// <summary>
/// Thrown when the API returns HTTP 429. Carries the server-provided
/// <see cref="RetryAfter"/> hint (seconds) when present in the response body.
/// </summary>
public sealed class RateLimitException(string message, int statusCode, string? body, double? retryAfter)
    : AsherException(message, statusCode, body)
{
    /// <summary>Seconds the caller should wait before retrying, if provided by the server.</summary>
    public double? RetryAfter { get; } = retryAfter;
}
