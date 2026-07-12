namespace Asher;

/// <summary>Configuration for <see cref="AsherClient"/>.</summary>
public sealed record AsherClientOptions
{
    /// <summary>API base URL. Defaults to the production Asher API.</summary>
    public string BaseUrl { get; init; } = "https://api.asher.cash";

    /// <summary>
    /// Maximum number of retries for network errors, 429s, and 5xx responses
    /// (in addition to the initial attempt). Defaults to 2 (3 attempts total), per
    /// the API's documented retry guidance.
    /// </summary>
    public int MaxRetries { get; init; } = 2;

    /// <summary>Per-request timeout. Defaults to 30 seconds.</summary>
    public TimeSpan Timeout { get; init; } = TimeSpan.FromSeconds(30);

    /// <summary>
    /// Base delay for exponential backoff between retries. Defaults to 500ms,
    /// doubling on each subsequent retry, capped at <see cref="MaxBackoff"/>, with
    /// jitter applied. Ignored for a given 429 retry when the server provides a
    /// <c>retry_after</c> value, which takes precedence.
    /// </summary>
    public TimeSpan InitialBackoff { get; init; } = TimeSpan.FromMilliseconds(500);

    /// <summary>Upper bound on computed backoff delay (before jitter). Defaults to 8 seconds.</summary>
    public TimeSpan MaxBackoff { get; init; } = TimeSpan.FromSeconds(8);

    /// <summary>
    /// An existing <see cref="HttpClient"/> to use instead of an internally managed
    /// one. When supplied, the caller owns its lifetime (it will not be disposed by
    /// <see cref="AsherClient"/>) and <see cref="Timeout"/> is not applied to it.
    /// </summary>
    public HttpClient? HttpClient { get; init; }
}
