namespace Asher.Exceptions;

/// <summary>Thrown when the API returns HTTP 401 — missing/invalid/inactive API key.</summary>
public sealed class AuthenticationException(string message, int statusCode, string? body)
    : AsherException(message, statusCode, body);
