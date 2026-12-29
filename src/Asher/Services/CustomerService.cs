using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using Asher.Internal;
using Asher.Models;

namespace Asher.Services;

/// <summary>
/// Client for the <c>/v1/customers</c> resource. Access via <see cref="AsherClient.Customers"/>.
/// </summary>
public sealed class CustomerService
{
    private readonly AsherTransport _transport;

    internal CustomerService(AsherTransport transport) => _transport = transport;

    /// <summary>Lists customers for one page. Requires the <c>customers:read</c> scope.</summary>
    public async Task<AsherList<Customer>> ListAsync(CustomerListOptions? options = null, CancellationToken cancellationToken = default)
    {
        var query = new Dictionary<string, string?>
        {
            ["page"] = options?.Page?.ToString(),
            ["limit"] = options?.Limit?.ToString(),
            ["search"] = options?.Search,
        };

        var body = await _transport.SendAsync(HttpMethod.Get, "/v1/customers", null, query, null, cancellationToken)
            .ConfigureAwait(false);
        var envelope = JsonSerializer.Deserialize<ListEnvelope>(body, AsherJsonOptions.Default)
            ?? throw new InvalidOperationException("Unexpected empty response body.");

        return new AsherList<Customer> { Data = envelope.Customers, Total = envelope.Total };
    }

    /// <summary>
    /// Transparently walks every page of customers, incrementing <c>page</c> until
    /// an empty page is returned.
    /// </summary>
    public async IAsyncEnumerable<Customer> ListAutoPagingAsync(
        CustomerListOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var current = options ?? new CustomerListOptions();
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
    /// Creates a customer. Requires the <c>customers:write</c> scope. Idempotent:
    /// auto-generates an <c>Idempotency-Key</c> unless <paramref name="idempotencyKey"/> is supplied.
    /// </summary>
    public async Task<Customer> CreateAsync(
        CustomerCreateOptions options,
        string? idempotencyKey = null,
        CancellationToken cancellationToken = default)
    {
        var body = await _transport.SendAsync(HttpMethod.Post, "/v1/customers", options, null, idempotencyKey, cancellationToken)
            .ConfigureAwait(false);
        var envelope = JsonSerializer.Deserialize<SingleEnvelope>(body, AsherJsonOptions.Default)
            ?? throw new InvalidOperationException("Unexpected empty response body.");

        return envelope.Customer;
    }

    /// <summary>
    /// Replaces a customer's details. Any property left null is cleared, so set
    /// the current value of everything you want to keep.
    /// </summary>
    public async Task<Customer> UpdateAsync(long id, CustomerUpdateOptions options, CancellationToken cancellationToken = default)
    {
        var body = await _transport.SendAsync(HttpMethod.Put, $"/v1/customers/{id}", options, null, null, cancellationToken)
            .ConfigureAwait(false);
        var envelope = JsonSerializer.Deserialize<SingleEnvelope>(body, AsherJsonOptions.Default)
            ?? throw new InvalidOperationException("Unexpected empty response body.");
        return envelope.Customer;
    }

    private sealed record ListEnvelope
    {
        [JsonPropertyName("total")]
        public int Total { get; init; }

        [JsonPropertyName("customers")]
        public IReadOnlyList<Customer> Customers { get; init; } = [];
    }

    private sealed record SingleEnvelope
    {
        [JsonPropertyName("customer")]
        public Customer Customer { get; init; } = null!;
    }
}
