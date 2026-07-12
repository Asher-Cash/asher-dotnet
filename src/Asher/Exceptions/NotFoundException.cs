namespace Asher.Exceptions;

/// <summary>Thrown when the API returns HTTP 404.</summary>
public sealed class NotFoundException(string message, int statusCode, string? body)
    : AsherException(message, statusCode, body);
