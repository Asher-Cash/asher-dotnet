namespace Asher.Exceptions;

/// <summary>Thrown when the API returns HTTP 403 — the API key lacks a required scope.</summary>
public sealed class PermissionException(string message, int statusCode, string? body)
    : AsherException(message, statusCode, body);
