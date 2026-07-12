using System.Security.Cryptography;
using System.Text;
using Asher;
using Asher.Exceptions;
using Xunit;

namespace Asher.Tests;

public class WebhookTests
{
    private const string Secret = "whsec_test_secret";
    private const string Payload = """{"id":"evt_1","type":"payment.succeeded","created":1699999999,"data":{"transaction_id":123,"status":"COMPLETED","amount":25.0,"amount_usd":25.0,"local_amount":null,"local_currency":"NGN","asset_symbol":"USDC","network":"SOL","tx_hash":"abc123","customer_email":"buyer@example.com","payment_link_id":5,"invoice_id":null,"invoice_number":null,"created_at":"2026-07-12T10:00:00Z"}}""";

    private static string Sign(string payload, long timestamp, string secret)
    {
        var signedPayload = $"{timestamp}.{payload}";
        var keyBytes = Encoding.UTF8.GetBytes(secret);
        var payloadBytes = Encoding.UTF8.GetBytes(signedPayload);
        var hash = HMACSHA256.HashData(keyBytes, payloadBytes);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    [Fact]
    public void ConstructEvent_WithValidSignature_ReturnsParsedEvent()
    {
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var signature = Sign(Payload, timestamp, Secret);
        var header = $"t={timestamp},v1={signature}";

        var evt = Webhook.ConstructEvent(Payload, header, Secret);

        Assert.Equal("evt_1", evt.Id);
        Assert.Equal("payment.succeeded", evt.Type);
        Assert.Equal(1699999999, evt.Created);

        var data = evt.GetData<Asher.Models.EventData>();
        Assert.NotNull(data);
        Assert.Equal(123, data!.TransactionId);
        Assert.Equal("COMPLETED", data.Status);
        Assert.Equal("USDC", data.AssetSymbol);
        Assert.Null(data.LocalAmount);
    }

    [Fact]
    public void ConstructEvent_WithTamperedPayload_ThrowsSignatureVerificationException()
    {
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var signature = Sign(Payload, timestamp, Secret);
        var header = $"t={timestamp},v1={signature}";

        var tamperedPayload = Payload.Replace("25.0", "999.0");

        var ex = Assert.Throws<SignatureVerificationException>(() =>
            Webhook.ConstructEvent(tamperedPayload, header, Secret));

        Assert.Contains("signature", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void ConstructEvent_WithWrongSecret_ThrowsSignatureVerificationException()
    {
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var signature = Sign(Payload, timestamp, "whsec_wrong_secret");
        var header = $"t={timestamp},v1={signature}";

        Assert.Throws<SignatureVerificationException>(() =>
            Webhook.ConstructEvent(Payload, header, Secret));
    }

    [Fact]
    public void ConstructEvent_WithExpiredTimestamp_ThrowsSignatureVerificationException()
    {
        var timestamp = DateTimeOffset.UtcNow.AddSeconds(-600).ToUnixTimeSeconds();
        var signature = Sign(Payload, timestamp, Secret);
        var header = $"t={timestamp},v1={signature}";

        var ex = Assert.Throws<SignatureVerificationException>(() =>
            Webhook.ConstructEvent(Payload, header, Secret, tolerance: 300));

        Assert.Contains("tolerance", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void ConstructEvent_WithMalformedHeader_ThrowsSignatureVerificationException()
    {
        Assert.Throws<SignatureVerificationException>(() =>
            Webhook.ConstructEvent(Payload, "not-a-valid-header", Secret));
    }

    [Fact]
    public void ConstructEvent_WithEmptyHeader_ThrowsSignatureVerificationException()
    {
        Assert.Throws<SignatureVerificationException>(() =>
            Webhook.ConstructEvent(Payload, string.Empty, Secret));
    }

    [Fact]
    public void ConstructEvent_WithPingEvent_ParsesPingData()
    {
        const string pingPayload = """{"id":"evt_ping","type":"ping","created":1699999999,"data":{"message":"This is a test event from Asher."}}""";
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var signature = Sign(pingPayload, timestamp, Secret);
        var header = $"t={timestamp},v1={signature}";

        var evt = Webhook.ConstructEvent(pingPayload, header, Secret);

        Assert.Equal("ping", evt.Type);
        var data = evt.GetData<Asher.Models.PingEventData>();
        Assert.Equal("This is a test event from Asher.", data!.Message);
    }

    [Fact]
    public void ConstructEvent_WithinCustomTolerance_Succeeds()
    {
        var timestamp = DateTimeOffset.UtcNow.AddSeconds(-500).ToUnixTimeSeconds();
        var signature = Sign(Payload, timestamp, Secret);
        var header = $"t={timestamp},v1={signature}";

        var evt = Webhook.ConstructEvent(Payload, header, Secret, tolerance: 600);

        Assert.Equal("evt_1", evt.Id);
    }
}
