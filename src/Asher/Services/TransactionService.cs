using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using Asher.Internal;
using Asher.Models;

namespace Asher.Services;

/// <summary>
/// Client for the <c>/v1/transactions</c> resource — read-only, since transactions
/// are produced by completed payments rather than created via the API. Access via
/// <see cref="AsherClient.Transactions"/>.
/// </summary>
public sealed class TransactionService
{
    private readonly AsherTransport _transport;

    internal TransactionService(AsherTransport transport) => _transport = transport;

    /// <summary>Lists transactions for one page. Requires the <c>transactions:read</c> scope.</summary>
    public async Task<AsherList<Transaction>> ListAsync(TransactionListOptions? options = null, CancellationToken cancellationToken = default)
    {
        var query = new Dictionary<string, string?>
        {
            ["page"] = options?.Page?.ToString(),
            ["limit"] = options?.Limit?.ToString(),
            ["status"] = options?.Status,
            ["search"] = options?.Search,
            ["date_from"] = options?.DateFrom,
            ["date_to"] = options?.DateTo,
        };

        var body = await _transport.SendAsync(HttpMethod.Get, "/v1/transactions", null, query, null, cancellationToken)
            .ConfigureAwait(false);
        var envelope = JsonSerializer.Deserialize<ListEnvelope>(body, AsherJsonOptions.Default)
            ?? throw new InvalidOperationException("Unexpected empty response body.");

        return new AsherList<Transaction> { Data = envelope.Transactions, Total = envelope.Total };
    }

    /// <summary>
    /// Transparently walks every page of transactions, incrementing <c>page</c>
    /// until an empty page is returned.
    /// </summary>
    public async IAsyncEnumerable<Transaction> ListAutoPagingAsync(
        TransactionListOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var current = options ?? new TransactionListOptions();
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
    /// Exports every transaction matching the given filters as a raw CSV file
    /// (no pagination — the server returns everything matching). Requires the
    /// <c>transactions:read</c> scope. The caller decides what to do with the bytes
    /// (write to disk, parse, etc).
    /// </summary>
    public async Task<byte[]> ExportAsync(TransactionExportOptions? options = null, CancellationToken cancellationToken = default)
    {
        var query = new Dictionary<string, string?>
        {
            ["status"] = options?.Status,
            ["search"] = options?.Search,
            ["date_from"] = options?.DateFrom,
            ["date_to"] = options?.DateTo,
        };

        return await _transport.SendRawAsync(HttpMethod.Get, "/v1/transactions/export", query, cancellationToken)
            .ConfigureAwait(false);
    }

    private sealed record ListEnvelope
    {
        [JsonPropertyName("total")]
        public int Total { get; init; }

        [JsonPropertyName("transactions")]
        public IReadOnlyList<Transaction> Transactions { get; init; } = [];
    }
}
