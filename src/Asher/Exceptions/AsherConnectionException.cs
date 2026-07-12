namespace Asher.Exceptions;

/// <summary>
/// Thrown for network-level failures (no response received) after all configured
/// retries are exhausted. Named <c>AsherConnectionException</c> rather than
/// <c>ConnectionException</c> to avoid confusion with BCL/framework types.
/// </summary>
public sealed class AsherConnectionException(string message, Exception? innerException = null)
    : AsherException(message, statusCode: 0, body: null, innerException: innerException);
