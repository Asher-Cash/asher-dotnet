namespace Asher.Exceptions;

/// <summary>Thrown for any other non-2xx response not covered by a more specific exception type.</summary>
public sealed class ApiException(string message, int statusCode, string? body)
    : AsherException(message, statusCode, body);
