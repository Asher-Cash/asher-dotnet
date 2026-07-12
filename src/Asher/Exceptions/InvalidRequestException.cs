namespace Asher.Exceptions;

/// <summary>
/// Thrown when the API returns HTTP 400 or 422 — validation failures. Server
/// messages are generic (e.g. "Bad request.") rather than field-level.
/// </summary>
public sealed class InvalidRequestException(string message, int statusCode, string? body)
    : AsherException(message, statusCode, body);
