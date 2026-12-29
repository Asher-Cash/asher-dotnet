using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using Asher.Internal;
using Asher.Models;

namespace Asher.Services;

/// <summary>
/// Client for the <c>/v1/payment-links</c> resource — shareable checkout links.
/// Access via <see cref="AsherClient.PaymentLinks"/>.
/// </summary>
public sealed class PaymentLinkService
{
    private readonly AsherTransport _transport;

    internal PaymentLinkService(AsherTransport transport) => _transport = transport;

    /// <summary>Lists payment links for one page. Requires the <c>payment_links:read</c> scope.</summary>
    public async Task<AsherList<PaymentLink>> ListAsync(PaymentLinkListOptions? options = null, CancellationToken cancellationToken = default)
    {
        var query = new Dictionary<string, string?>
        {
            ["page"] = options?.Page?.ToString(),
            ["limit"] = options?.Limit?.ToString(),
        };

        var body = await _transport.SendAsync(HttpMethod.Get, "/v1/payment-links", null, query, null, cancellationToken)
            .ConfigureAwait(false);
        var envelope = JsonSerializer.Deserialize<ListEnvelope>(body, AsherJsonOptions.Default)
            ?? throw new InvalidOperationException("Unexpected empty response body.");

        return new AsherList<PaymentLink> { Data = envelope.PaymentLinks, Total = envelope.Total };
    }

    /// <summary>
    /// Transparently walks every page of payment links, incrementing <c>page</c>
    /// until an empty page is returned.
    /// </summary>
    public async IAsyncEnumerable<PaymentLink> ListAutoPagingAsync(
        PaymentLinkListOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var current = options ?? new PaymentLinkListOptions();
        var page = current.Page ?? 1;

        while (true)
        {
            var result = await ListAsync(current with { Page = page }, cancellationToken).ConfigureAwait(false);
            if (result.Data.Count == 0)
            {
                yield break;
            }

            foreach (var item in result.Data)
            {
                yield return item;
            }

            page++;
        }
    }

    /// <summary>
    /// Creates a payment link. Requires the <c>payment_links:write</c> scope. Idempotent:
    /// auto-generates an <c>Idempotency-Key</c> unless <paramref name="idempotencyKey"/> is supplied.
    /// </summary>
    public async Task<PaymentLink> CreateAsync(
        PaymentLinkCreateOptions options,
        string? idempotencyKey = null,
        CancellationToken cancellationToken = default)
    {
        var body = await _transport.SendAsync(HttpMethod.Post, "/v1/payment-links", options, null, idempotencyKey, cancellationToken)
            .ConfigureAwait(false);
        var envelope = JsonSerializer.Deserialize<SingleEnvelope>(body, AsherJsonOptions.Default)
            ?? throw new InvalidOperationException("Unexpected empty response body.");

        return envelope.PaymentLink;
    }

    /// <summary>
    /// Replaces a payment link's details. Any property left null is cleared (a null
    /// expiry removes it), so set the current value of everything you want to keep.
    /// The one exception is the product: left null, the link keeps it; 0 goes back to
    /// your default product. The amount, asset and currency can't be changed.
    /// </summary>
    public async Task<PaymentLink> UpdateAsync(long id, PaymentLinkUpdateOptions options, CancellationToken cancellationToken = default)
    {
        var body = await _transport.SendAsync(HttpMethod.Put, $"/v1/payment-links/{id}", options, null, null, cancellationToken)
            .ConfigureAwait(false);
        var envelope = JsonSerializer.Deserialize<SingleEnvelope>(body, AsherJsonOptions.Default)
            ?? throw new InvalidOperationException("Unexpected empty response body.");
        return envelope.PaymentLink;
    }

    /// <summary>Deactivates a payment link. Requires the <c>payment_links:write</c> scope.</summary>
    public async Task<AsherActionResult> DeactivateAsync(long id, CancellationToken cancellationToken = default)
    {
        var body = await _transport.SendAsync(HttpMethod.Put, $"/v1/payment-links/{id}/deactivate", null, null, null, cancellationToken)
            .ConfigureAwait(false);
        return JsonSerializer.Deserialize<AsherActionResult>(body, AsherJsonOptions.Default)
            ?? throw new InvalidOperationException("Unexpected empty response body.");
    }

    private sealed record ListEnvelope
    {
        [JsonPropertyName("total")]
        public int Total { get; init; }

        [JsonPropertyName("payment_links")]
        public IReadOnlyList<PaymentLink> PaymentLinks { get; init; } = [];
    }

    private sealed record SingleEnvelope
    {
        [JsonPropertyName("payment_link")]
        public PaymentLink PaymentLink { get; init; } = null!;
    }
}
