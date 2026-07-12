using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Asher.Exceptions;
using Asher.Internal;
using Asher.Models;

namespace Asher;

/// <summary>
/// Local helper for verifying inbound webhook deliveries from Asher. This does not
/// make any network calls — it verifies the <c>Asher-Signature</c> header against
/// the raw request body using a shared webhook signing secret.
/// </summary>
public static class Webhook
{
    /// <summary>
    /// Verifies the signature of an inbound webhook request and returns the parsed
    /// <see cref="Event"/> on success.
    /// </summary>
    /// <param name="payload">
    /// The exact raw request body bytes/string, unmodified. This must be the raw
    /// bytes read directly off the request — not a re-serialized or re-parsed form
    /// of the JSON — since re-serialization can reorder/reformat fields and break
    /// the signature.
    /// </param>
    /// <param name="sigHeader">
    /// The verbatim value of the <c>Asher-Signature</c> request header, shaped like
    /// <c>t=1699999999,v1=&lt;hex-hmac-sha256&gt;</c>.
    /// </param>
    /// <param name="secret">Your webhook signing secret.</param>
    /// <param name="tolerance">
    /// Maximum allowed age (seconds) of the signature's timestamp before it's
    /// rejected as a possible replay. Defaults to 300 (5 minutes).
    /// </param>
    /// <exception cref="SignatureVerificationException">
    /// Thrown when the header is malformed, the signature does not match, or the
    /// timestamp is outside <paramref name="tolerance"/>. The message indicates
    /// which check failed.
    /// </exception>
    public static Event ConstructEvent(string payload, string sigHeader, string secret, int tolerance = 300)
    {
        var (timestamp, signatures) = ParseSignatureHeader(payload, sigHeader);

        var expectedSignature = ComputeSignature(secret, timestamp, payload);
        var matched = signatures.Any(candidate => ConstantTimeHexEquals(expectedSignature, candidate));
        if (!matched)
        {
            throw new SignatureVerificationException(
                "Webhook signature verification failed: no signatures found matching the expected signature for this payload.",
                payload,
                sigHeader);
        }

        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        if (Math.Abs(now - timestamp) > tolerance)
        {
            throw new SignatureVerificationException(
                $"Webhook signature verification failed: timestamp ({timestamp}) outside the tolerance zone ({tolerance}s).",
                payload,
                sigHeader);
        }

        try
        {
            var evt = JsonSerializer.Deserialize<Event>(payload, AsherJsonOptions.Default);
            if (evt is null)
            {
                throw new SignatureVerificationException(
                    "Webhook signature verification succeeded, but the payload could not be parsed as an event (empty/null body).",
                    payload,
                    sigHeader);
            }
            return evt;
        }
        catch (JsonException ex)
        {
            throw new SignatureVerificationException(
                $"Webhook signature verification succeeded, but the payload is not valid JSON: {ex.Message}",
                payload,
                sigHeader);
        }
    }

    private static (long Timestamp, List<string> Signatures) ParseSignatureHeader(string payload, string sigHeader)
    {
        if (string.IsNullOrWhiteSpace(sigHeader))
        {
            throw new SignatureVerificationException(
                "Webhook signature verification failed: the Asher-Signature header is missing or empty.",
                payload,
                sigHeader);
        }

        long? timestamp = null;
        var signatures = new List<string>();

        foreach (var part in sigHeader.Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            var kv = part.Split('=', 2);
            if (kv.Length != 2)
            {
                continue;
            }

            var key = kv[0].Trim();
            var value = kv[1].Trim();

            if (key == "t")
            {
                if (long.TryParse(value, out var parsedTimestamp))
                {
                    timestamp = parsedTimestamp;
                }
            }
            else if (key == "v1")
            {
                signatures.Add(value);
            }
        }

        if (timestamp is null || signatures.Count == 0)
        {
            throw new SignatureVerificationException(
                "Webhook signature verification failed: unable to extract a valid timestamp ('t') and signature ('v1') from the Asher-Signature header.",
                payload,
                sigHeader);
        }

        return (timestamp.Value, signatures);
    }

    private static string ComputeSignature(string secret, long timestamp, string payload)
    {
        var signedPayload = $"{timestamp}.{payload}";
        var keyBytes = Encoding.UTF8.GetBytes(secret);
        var payloadBytes = Encoding.UTF8.GetBytes(signedPayload);
        var hash = HMACSHA256.HashData(keyBytes, payloadBytes);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    private static bool ConstantTimeHexEquals(string expectedHex, string candidateHex)
    {
        // Compare raw bytes (not the hex strings) via a fixed-time comparison. If
        // either side isn't valid hex, fall back to comparing UTF8 bytes of equal
        // length so malformed input still gets a constant-time comparison rather
        // than a short-circuiting string compare.
        if (TryHexToBytes(expectedHex, out var expectedBytes) && TryHexToBytes(candidateHex, out var candidateBytes))
        {
            return expectedBytes.Length == candidateBytes.Length
                && CryptographicOperations.FixedTimeEquals(expectedBytes, candidateBytes);
        }

        var expectedUtf8 = Encoding.UTF8.GetBytes(expectedHex);
        var candidateUtf8 = Encoding.UTF8.GetBytes(candidateHex);
        return expectedUtf8.Length == candidateUtf8.Length
            && CryptographicOperations.FixedTimeEquals(expectedUtf8, candidateUtf8);
    }

    private static bool TryHexToBytes(string hex, out byte[] bytes)
    {
        try
        {
            bytes = Convert.FromHexString(hex);
            return true;
        }
        catch (FormatException)
        {
            bytes = [];
            return false;
        }
    }
}
