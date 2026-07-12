using Asher.Internal;
using Asher.Services;

namespace Asher;

/// <summary>
/// Entry point for the Asher SDK. Construct one <see cref="AsherClient"/> per API
/// key (typically as a singleton in your application) and use its resource
/// properties (<see cref="PaymentLinks"/>, <see cref="Invoices"/>,
/// <see cref="Transactions"/>, <see cref="Customers"/>) to call the API.
/// </summary>
/// <example>
/// <code>
/// var client = new AsherClient("sk_test_...");
/// var link = await client.PaymentLinks.CreateAsync(new PaymentLinkCreateOptions
/// {
///     Title = "Invoice #123",
///     Amount = 25.0,
///     Currency = "NGN",
/// });
/// </code>
/// </example>
public sealed class AsherClient : IDisposable
{
    private readonly AsherTransport _transport;

    /// <summary>Client for the <c>/v1/payment-links</c> resource.</summary>
    public PaymentLinkService PaymentLinks { get; }

    /// <summary>Client for the <c>/v1/invoices</c> resource.</summary>
    public InvoiceService Invoices { get; }

    /// <summary>Client for the <c>/v1/transactions</c> resource.</summary>
    public TransactionService Transactions { get; }

    /// <summary>Client for the <c>/v1/customers</c> resource.</summary>
    public CustomerService Customers { get; }

    /// <summary>
    /// Creates a new client authenticated with <paramref name="apiKey"/>.
    /// </summary>
    /// <param name="apiKey">
    /// Your Asher secret key (<c>sk_test_...</c> for sandbox, <c>sk_live_...</c> for
    /// live) — the key itself determines which environment requests operate in.
    /// </param>
    /// <param name="options">Optional client configuration (base URL, retries, timeout, ...).</param>
    public AsherClient(string apiKey, AsherClientOptions? options = null)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new ArgumentException("An Asher API key is required.", nameof(apiKey));
        }

        _transport = new AsherTransport(apiKey, options ?? new AsherClientOptions());

        PaymentLinks = new PaymentLinkService(_transport);
        Invoices = new InvoiceService(_transport);
        Transactions = new TransactionService(_transport);
        Customers = new CustomerService(_transport);
    }

    /// <summary>
    /// Disposes the underlying <see cref="HttpClient"/>, unless it was supplied by
    /// the caller via <see cref="AsherClientOptions.HttpClient"/> (in which case the
    /// caller owns its lifetime).
    /// </summary>
    public void Dispose() => _transport.Dispose();
}
