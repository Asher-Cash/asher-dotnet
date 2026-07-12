using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using Asher.Internal;
using Asher.Models;

namespace Asher.Services;

/// <summary>
/// Client for the <c>/v1/invoices</c> resource. Access via <see cref="AsherClient.Invoices"/>.
/// </summary>
public sealed class InvoiceService
{
    private readonly AsherTransport _transport;

    internal InvoiceService(AsherTransport transport) => _transport = transport;

    /// <summary>Lists invoices for one page. Requires the <c>invoices:read</c> scope.</summary>
    public async Task<AsherList<Invoice>> ListAsync(InvoiceListOptions? options = null, CancellationToken cancellationToken = default)
    {
        var query = new Dictionary<string, string?>
        {
            ["page"] = options?.Page?.ToString(),
            ["limit"] = options?.Limit?.ToString(),
            ["status"] = options?.Status,
        };

        var body = await _transport.SendAsync(HttpMethod.Get, "/v1/invoices", null, query, null, cancellationToken)
            .ConfigureAwait(false);
        var envelope = JsonSerializer.Deserialize<ListEnvelope>(body, AsherJsonOptions.Default)
            ?? throw new InvalidOperationException("Unexpected empty response body.");

        return new AsherList<Invoice> { Data = envelope.Invoices, Total = envelope.Total };
    }

    /// <summary>
    /// Transparently walks every page of invoices, incrementing <c>page</c> until an
    /// empty page is returned.
    /// </summary>
    public async IAsyncEnumerable<Invoice> ListAutoPagingAsync(
        InvoiceListOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var current = options ?? new InvoiceListOptions();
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
    /// Creates an invoice. Requires the <c>invoices:write</c> scope. Idempotent:
    /// auto-generates an <c>Idempotency-Key</c> unless <paramref name="idempotencyKey"/> is supplied.
    /// </summary>
    public async Task<Invoice> CreateAsync(
        InvoiceCreateOptions options,
        string? idempotencyKey = null,
        CancellationToken cancellationToken = default)
    {
        var body = await _transport.SendAsync(HttpMethod.Post, "/v1/invoices", options, null, idempotencyKey, cancellationToken)
            .ConfigureAwait(false);
        var envelope = JsonSerializer.Deserialize<SingleEnvelope>(body, AsherJsonOptions.Default)
            ?? throw new InvalidOperationException("Unexpected empty response body.");

        return envelope.Invoice;
    }

    /// <summary>
    /// Updates an invoice. Requires the <c>invoices:write</c> scope. Only invoices in
    /// <c>DRAFT</c> status can be edited — the server returns a 400
    /// <see cref="Exceptions.InvalidRequestException"/> otherwise.
    /// </summary>
    public async Task<Invoice> UpdateAsync(
        long id,
        InvoiceCreateOptions options,
        CancellationToken cancellationToken = default)
    {
        var body = await _transport.SendAsync(HttpMethod.Put, $"/v1/invoices/{id}", options, null, null, cancellationToken)
            .ConfigureAwait(false);
        var envelope = JsonSerializer.Deserialize<SingleEnvelope>(body, AsherJsonOptions.Default)
            ?? throw new InvalidOperationException("Unexpected empty response body.");

        return envelope.Invoice;
    }

    /// <summary>
    /// Sends an invoice to the customer. Requires the <c>invoices:write</c> scope.
    /// Idempotent: auto-generates an <c>Idempotency-Key</c> unless
    /// <paramref name="idempotencyKey"/> is supplied.
    /// </summary>
    public async Task<AsherActionResult> SendAsync(
        long id,
        string? idempotencyKey = null,
        CancellationToken cancellationToken = default)
    {
        var body = await _transport.SendAsync(HttpMethod.Post, $"/v1/invoices/{id}/send", null, null, idempotencyKey, cancellationToken)
            .ConfigureAwait(false);
        return JsonSerializer.Deserialize<AsherActionResult>(body, AsherJsonOptions.Default)
            ?? throw new InvalidOperationException("Unexpected empty response body.");
    }

    private sealed record ListEnvelope
    {
        [JsonPropertyName("total")]
        public int Total { get; init; }

        [JsonPropertyName("invoices")]
        public IReadOnlyList<Invoice> Invoices { get; init; } = [];
    }

    private sealed record SingleEnvelope
    {
        [JsonPropertyName("invoice")]
        public Invoice Invoice { get; init; } = null!;
    }
}
