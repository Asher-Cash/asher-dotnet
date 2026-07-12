using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Asher.Exceptions;

namespace Asher.Internal;

/// <summary>
/// Owns the actual HTTP plumbing for <see cref="AsherClient"/>: request building,
/// query-string construction, idempotency-key injection, retry/backoff, and
/// mapping non-2xx responses onto the typed <see cref="AsherException"/> hierarchy.
/// </summary>
internal sealed class AsherTransport : IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly bool _ownsHttpClient;
    private readonly string _apiKey;
    private readonly AsherClientOptions _options;
    private readonly Random _random = new();

    public AsherTransport(string apiKey, AsherClientOptions options)
    {
        _apiKey = apiKey;
        _options = options;

        if (options.HttpClient is not null)
        {
            _httpClient = options.HttpClient;
            _ownsHttpClient = false;
        }
        else
        {
            _httpClient = new HttpClient { Timeout = options.Timeout };
            _ownsHttpClient = true;
        }
    }

    /// <summary>
    /// Sends a request and returns the raw response body string on success (2xx).
    /// Throws a typed <see cref="AsherException"/> subtype on failure, after
    /// exhausting retries for retryable failures.
    /// </summary>
    public async Task<string> SendAsync(
        HttpMethod method,
        string path,
        object? jsonBody,
        IReadOnlyDictionary<string, string?>? query,
        string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        var response = await SendWithRetriesAsync(method, path, jsonBody, query, idempotencyKey, cancellationToken)
            .ConfigureAwait(false);
        using (response)
        {
            var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                throw BuildException(response, body);
            }
            return body;
        }
    }

    /// <summary>
    /// Sends a GET request and returns the raw response bytes on success — used for
    /// endpoints that return a non-JSON payload (e.g. the CSV transaction export).
    /// </summary>
    public async Task<byte[]> SendRawAsync(
        HttpMethod method,
        string path,
        IReadOnlyDictionary<string, string?>? query,
        CancellationToken cancellationToken)
    {
        var response = await SendWithRetriesAsync(method, path, null, query, null, cancellationToken)
            .ConfigureAwait(false);
        using (response)
        {
            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
                throw BuildException(response, body);
            }
            return await response.Content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<HttpResponseMessage> SendWithRetriesAsync(
        HttpMethod method,
        string path,
        object? jsonBody,
        IReadOnlyDictionary<string, string?>? query,
        string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        var effectiveIdempotencyKey = method == HttpMethod.Post
            ? idempotencyKey ?? Guid.NewGuid().ToString()
            : idempotencyKey;

        var attempt = 0;
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            using var request = BuildRequest(method, path, jsonBody, query, effectiveIdempotencyKey);

            HttpResponseMessage? response = null;
            Exception? networkException = null;
            try
            {
                response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                // Timeout (HttpClient surfaces this as a cancellation not requested by our token).
                networkException = new TimeoutException($"Request to {path} timed out after {_options.Timeout}.");
            }
            catch (HttpRequestException ex)
            {
                networkException = ex;
            }

            var isLastAttempt = attempt >= _options.MaxRetries;

            if (networkException is not null)
            {
                if (isLastAttempt)
                {
                    throw new AsherConnectionException(
                        $"Network error communicating with Asher API after {attempt + 1} attempt(s): {networkException.Message}",
                        networkException);
                }

                await DelayBeforeRetryAsync(attempt, retryAfterSeconds: null, cancellationToken).ConfigureAwait(false);
                attempt++;
                continue;
            }

            // response is guaranteed non-null here since networkException was null.
            if (IsRetryableStatus(response!.StatusCode) && !isLastAttempt)
            {
                var retryAfterSeconds = await TryReadRetryAfterAsync(response, cancellationToken).ConfigureAwait(false);
                response.Dispose();
                await DelayBeforeRetryAsync(attempt, retryAfterSeconds, cancellationToken).ConfigureAwait(false);
                attempt++;
                continue;
            }

            return response!;
        }
    }

    private HttpRequestMessage BuildRequest(
        HttpMethod method,
        string path,
        object? jsonBody,
        IReadOnlyDictionary<string, string?>? query,
        string? idempotencyKey)
    {
        var url = BuildUrl(path, query);
        var request = new HttpRequestMessage(method, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        if (idempotencyKey is not null)
        {
            request.Headers.Add("Idempotency-Key", idempotencyKey);
        }

        if (jsonBody is not null)
        {
            var json = JsonSerializer.Serialize(jsonBody, jsonBody.GetType(), AsherJsonOptions.Default);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        return request;
    }

    private string BuildUrl(string path, IReadOnlyDictionary<string, string?>? query)
    {
        var baseUrl = _options.BaseUrl.TrimEnd('/');
        var url = $"{baseUrl}{path}";

        if (query is null || query.Count == 0)
        {
            return url;
        }

        var parts = new List<string>();
        foreach (var (key, value) in query)
        {
            if (value is null)
            {
                continue;
            }
            parts.Add($"{Uri.EscapeDataString(key)}={Uri.EscapeDataString(value)}");
        }

        return parts.Count == 0 ? url : $"{url}?{string.Join("&", parts)}";
    }

    private static bool IsRetryableStatus(HttpStatusCode statusCode)
    {
        var code = (int)statusCode;
        return code == 429 || code == 500 || code == 502 || code == 503 || code == 504;
    }

    private static async Task<double?> TryReadRetryAfterAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.StatusCode != (HttpStatusCode)429)
        {
            return null;
        }

        if (response.Headers.TryGetValues("Retry-After", out var values)
            && double.TryParse(values.FirstOrDefault(), out var headerSeconds))
        {
            return headerSeconds;
        }

        try
        {
            var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.TryGetProperty("retry_after", out var retryAfterElement)
                && retryAfterElement.TryGetDouble(out var retryAfter))
            {
                return retryAfter;
            }
        }
        catch (JsonException)
        {
            // fall through to null
        }

        return null;
    }

    private async Task DelayBeforeRetryAsync(int attempt, double? retryAfterSeconds, CancellationToken cancellationToken)
    {
        TimeSpan delay;
        if (retryAfterSeconds is { } seconds && seconds > 0)
        {
            delay = TimeSpan.FromSeconds(seconds);
        }
        else
        {
            var backoffMs = _options.InitialBackoff.TotalMilliseconds * Math.Pow(2, attempt);
            var cappedMs = Math.Min(backoffMs, _options.MaxBackoff.TotalMilliseconds);
            // Full jitter: a random delay between 0 and the computed cap.
            var jitteredMs = _random.NextDouble() * cappedMs;
            delay = TimeSpan.FromMilliseconds(jitteredMs);
        }

        await Task.Delay(delay, cancellationToken).ConfigureAwait(false);
    }

    private static AsherException BuildException(HttpResponseMessage response, string body)
    {
        var statusCode = (int)response.StatusCode;
        var message = ExtractMessage(body) ?? response.ReasonPhrase ?? $"Request failed with status {statusCode}.";

        return statusCode switch
        {
            401 => new AuthenticationException(message, statusCode, body),
            403 => new PermissionException(message, statusCode, body),
            404 => new NotFoundException(message, statusCode, body),
            400 or 422 => new InvalidRequestException(message, statusCode, body),
            429 => new RateLimitException(message, statusCode, body, ExtractRetryAfter(body)),
            _ => new ApiException(message, statusCode, body),
        };
    }

    private static string? ExtractMessage(string body)
    {
        try
        {
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.ValueKind == JsonValueKind.Object
                && doc.RootElement.TryGetProperty("message", out var messageElement)
                && messageElement.ValueKind == JsonValueKind.String)
            {
                return messageElement.GetString();
            }
        }
        catch (JsonException)
        {
            // Non-JSON body; fall back to null.
        }

        return null;
    }

    private static double? ExtractRetryAfter(string body)
    {
        try
        {
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.ValueKind == JsonValueKind.Object
                && doc.RootElement.TryGetProperty("retry_after", out var retryAfterElement)
                && retryAfterElement.TryGetDouble(out var retryAfter))
            {
                return retryAfter;
            }
        }
        catch (JsonException)
        {
            // Non-JSON body; fall back to null.
        }

        return null;
    }

    public void Dispose()
    {
        if (_ownsHttpClient)
        {
            _httpClient.Dispose();
        }
    }
}
