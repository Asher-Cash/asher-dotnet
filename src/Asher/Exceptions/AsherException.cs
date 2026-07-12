namespace Asher.Exceptions;

/// <summary>
/// Base type for all exceptions raised by the Asher SDK. Thrown for non-2xx API
/// responses (via one of its subtypes) and, in the case of
/// <see cref="AsherConnectionException"/>, for network-level failures after retries
/// are exhausted.
/// </summary>
public class AsherException : Exception
{
    /// <summary>
    /// The HTTP status code returned by the API, or <c>0</c> when no response was
    /// received (e.g. <see cref="AsherConnectionException"/>).
    /// </summary>
    public int StatusCode { get; }

    /// <summary>The raw, unparsed response body, if one was received.</summary>
    public string? Body { get; }

    public AsherException(string message, int statusCode = 0, string? body = null, Exception? innerException = null)
        : base(message, innerException)
    {
        StatusCode = statusCode;
        Body = body;
    }
}
