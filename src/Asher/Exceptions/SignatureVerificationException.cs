namespace Asher.Exceptions;

/// <summary>
/// Thrown by <see cref="Asher.Webhook.ConstructEvent"/> when webhook signature
/// verification fails — bad header format, signature mismatch, or an expired
/// timestamp. <see cref="Exception.Message"/> indicates which check failed.
/// </summary>
public sealed class SignatureVerificationException(string message, string? payload = null, string? sigHeader = null)
    : AsherException(message)
{
    /// <summary>The raw payload that failed verification, if available.</summary>
    public string? Payload { get; } = payload;

    /// <summary>The raw <c>Asher-Signature</c> header value that failed verification, if available.</summary>
    public string? SigHeader { get; } = sigHeader;
}
