# Asher.Net

The official .NET SDK for the [Asher](https://asher.cash) API — accept stablecoin
payments from customers and settle to local currency. This library wraps Asher's
`/v1` REST API with typed models, async/await methods, automatic retries, and
webhook signature verification for ASP.NET Core (and any .NET 8+) server
applications.

## Install

The package is not on NuGet yet. Until it is, clone the repository next to your project
and reference it:

```
git clone https://github.com/Asher-Cash/asher-dotnet.git
dotnet add reference ./asher-dotnet/src/Asher/Asher.csproj
```

Targets `net8.0`. No external dependencies — built entirely on
`System.Net.Http.HttpClient` and `System.Text.Json`.

## Quickstart

```csharp
using Asher;
using Asher.Models;

var client = new AsherClient("sk_test_...");

var link = await client.PaymentLinks.CreateAsync(new PaymentLinkCreateOptions
{
    Title = "Order #1042",
    Amount = 25.00,
    Currency = "NGN",
    RedirectUrl = "https://example.com/thank-you",
});

Console.WriteLine($"Share this with your customer: https://pay.asher.cash/{link.Slug}");
```

Register `AsherClient` as a singleton in ASP.NET Core so the underlying
`HttpClient` is reused across requests:

```csharp
builder.Services.AddSingleton(new AsherClient(
    builder.Configuration["Asher:SecretKey"]!,
    new AsherClientOptions { MaxRetries = 3 }));
```

`AsherClient` implements `IDisposable`. If you supply your own `HttpClient` via
`AsherClientOptions.HttpClient` (e.g. one obtained from `IHttpClientFactory`),
`AsherClient` will not dispose it — you keep ownership.

## Client configuration

```csharp
var client = new AsherClient("sk_live_...", new AsherClientOptions
{
    BaseUrl = "https://api.asher.cash", // default
    MaxRetries = 2,                     // default: 2 retries (3 attempts total)
    Timeout = TimeSpan.FromSeconds(30), // default
    InitialBackoff = TimeSpan.FromMilliseconds(500), // default
    MaxBackoff = TimeSpan.FromSeconds(8),             // default
});
```

Your secret key (`sk_test_...` for sandbox, `sk_live_...` for live) determines
which environment requests operate in — there is no separate environment flag.

## Method reference

| Resource | Method | HTTP | Scope required |
|---|---|---|---|
| `client.PaymentLinks` | `ListAsync(options?, ct)` | `GET /v1/payment-links` | `payment_links:read` |
| | `ListAutoPagingAsync(options?, ct)` | `GET /v1/payment-links` (paged) | `payment_links:read` |
| | `CreateAsync(options, idempotencyKey?, ct)` | `POST /v1/payment-links` | `payment_links:write` |
| | `UpdateAsync(id, options, ct)` | `PUT /v1/payment-links/{id}` | `payment_links:write` |
| | `DeactivateAsync(id, ct)` | `PUT /v1/payment-links/{id}/deactivate` | `payment_links:write` |
| `client.Invoices` | `ListAsync(options?, ct)` | `GET /v1/invoices` | `invoices:read` |
| | `ListAutoPagingAsync(options?, ct)` | `GET /v1/invoices` (paged) | `invoices:read` |
| | `CreateAsync(options, idempotencyKey?, ct)` | `POST /v1/invoices` | `invoices:write` |
| | `UpdateAsync(id, options, ct)` | `PUT /v1/invoices/{id}` | `invoices:write` |
| | `SendAsync(id, idempotencyKey?, ct)` | `POST /v1/invoices/{id}/send` | `invoices:write` |
| `client.Transactions` | `ListAsync(options?, ct)` | `GET /v1/transactions` | `transactions:read` |
| | `ListAutoPagingAsync(options?, ct)` | `GET /v1/transactions` (paged) | `transactions:read` |
| | `ExportAsync(options?, ct)` | `GET /v1/transactions/export` | `transactions:read` |
| `client.Customers` | `ListAsync(options?, ct)` | `GET /v1/customers` | `customers:read` |
| | `ListAutoPagingAsync(options?, ct)` | `GET /v1/customers` (paged) | `customers:read` |
| | `CreateAsync(options, idempotencyKey?, ct)` | `POST /v1/customers` | `customers:write` |
| | `UpdateAsync(id, options, ct)` | `PUT /v1/customers/{id}` | `customers:write` |
| `Webhook` | `Webhook.ConstructEvent(payload, sigHeader, secret, tolerance?)` | — (local verification, no network call) | — |

`PaymentLinks.UpdateAsync` and `Customers.UpdateAsync` replace the record: any field you leave out is
cleared, so pass the current value of everything you want to keep. The one exception
is a payment link's `ProductId`, which stays as it is when you leave it out (`0` goes
back to your default product). A link's amount, asset and currency can't be changed
after it is created.

```csharp
await client.Customers.UpdateAsync(customer.Id, new CustomerUpdateOptions
{
    Email = customer.Email,
    Name = customer.Name,
    Phone = "+2348012345678",
    Notes = customer.Notes,
});
```

Every network-calling method is `async Task<T>` (or `IAsyncEnumerable<T>` for
auto-paging) and accepts an optional trailing `CancellationToken`.

### Listing and pagination

`ListAsync` returns one page as an `AsherList<T>` (`Data` + `Total`, where `Total`
is the grand total matching the query across all pages, not just the current
page):

```csharp
var page = await client.PaymentLinks.ListAsync(new PaymentLinkListOptions { Page = 1, Limit = 50 });
foreach (var link in page.Data) { /* ... */ }
```

`ListAutoPagingAsync` transparently walks every page for you using C#'s native
`IAsyncEnumerable<T>`:

```csharp
await foreach (var link in client.PaymentLinks.ListAutoPagingAsync())
{
    Console.WriteLine(link.Title);
}
```

### Exporting transactions

`Transactions.ExportAsync` returns the raw CSV bytes (the API returns
`Content-Type: text/csv` for this endpoint, not the standard JSON envelope) — the
SDK does not parse it for you:

```csharp
var csvBytes = await client.Transactions.ExportAsync(new TransactionExportOptions
{
    DateFrom = "2026-01-01",
    DateTo = "2026-06-30",
});
await File.WriteAllBytesAsync("transactions.csv", csvBytes);
```

## Idempotency

Every `POST` method (`PaymentLinks.CreateAsync`, `Invoices.CreateAsync`,
`Invoices.SendAsync`, `Customers.CreateAsync`) automatically generates a UUID v4
and sends it as the `Idempotency-Key` header if you don't supply one. The API
caches the first response for a given key for 24 hours (scoped per API key) and
replays it verbatim on retry — including cached error responses — which is what
makes it safe for the SDK to auto-retry POSTs.

Pass your own key to correlate retries across process restarts, e.g. keyed off
your own order ID:

```csharp
var link = await client.PaymentLinks.CreateAsync(options, idempotencyKey: $"order-{orderId}");
```

## Retry behavior

The SDK automatically retries:

- network/connection failures (before giving up and throwing `AsherConnectionException`)
- `429 Too Many Requests`
- `500`, `502`, `503`, `504`

Other 4xx responses (400, 401, 403, 404, 422) are never retried — they represent
a problem with the request itself, not a transient failure.

Retries use exponential backoff with full jitter: starting around `InitialBackoff`
(default 500ms), doubling each attempt, capped at `MaxBackoff` (default 8s), up to
`MaxRetries` retries (default 2, i.e. 3 attempts total). On a `429`, the SDK
prefers the server's `retry_after` value (from the response body or `Retry-After`
header) over the computed backoff when present.

## Error handling

All exceptions derive from `Asher.Exceptions.AsherException`, which carries
`StatusCode` (`int`), `Message` (via base `Exception.Message`), and `Body` (the
raw response string, if any):

```csharp
using Asher.Exceptions;

try
{
    await client.PaymentLinks.CreateAsync(new PaymentLinkCreateOptions { Title = "" });
}
catch (InvalidRequestException ex)
{
    // HTTP 400 / 422 — validation failure
}
catch (AuthenticationException ex)
{
    // HTTP 401 — missing/invalid/inactive API key
}
catch (PermissionException ex)
{
    // HTTP 403 — API key lacks the required scope
}
catch (NotFoundException ex)
{
    // HTTP 404
}
catch (RateLimitException ex)
{
    // HTTP 429 (after retries exhausted) — ex.RetryAfter is seconds, if provided
}
catch (ApiException ex)
{
    // any other non-2xx response
}
catch (AsherConnectionException ex)
{
    // network-level failure, after retries exhausted
}
```

## Webhook signature verification

Asher signs webhook deliveries with an `Asher-Signature` header shaped like
`t=1699999999,v1=<hex-hmac-sha256>`. Verify it with `Webhook.ConstructEvent`,
which throws `SignatureVerificationException` (naming which check failed) if the
header is malformed, the signature doesn't match, or the timestamp is outside the
allowed tolerance (replay protection).

**This requires the exact raw request body bytes.** ASP.NET Core's default model
binding (`[FromBody]`) deserializes and re-serializes JSON, which can reorder or
reformat it and break the signature. Read the raw body yourself, before any model
binding touches the request:

### Minimal API

```csharp
app.MapPost("/webhooks/asher", async (HttpContext context) =>
{
    context.Request.EnableBuffering();
    using var reader = new StreamReader(context.Request.Body, leaveOpen: true);
    var payload = await reader.ReadToEndAsync();

    var sigHeader = context.Request.Headers["Asher-Signature"].ToString();

    try
    {
        var evt = Webhook.ConstructEvent(payload, sigHeader, webhookSecret);

        switch (evt.Type)
        {
            case "payment.succeeded":
                var data = evt.GetData<EventData>();
                // fulfil the order, mark it paid, etc.
                break;
            case "ping":
                break;
        }

        return Results.Ok();
    }
    catch (SignatureVerificationException)
    {
        return Results.Unauthorized();
    }
});
```

### Controller

```csharp
[ApiController]
[Route("webhooks/asher")]
public class AsherWebhookController : ControllerBase
{
    private readonly string _webhookSecret;

    public AsherWebhookController(IConfiguration config) =>
        _webhookSecret = config["Asher:WebhookSecret"]!;

    [HttpPost]
    public async Task<IActionResult> Handle()
    {
        Request.EnableBuffering();
        using var reader = new StreamReader(Request.Body, leaveOpen: true);
        var payload = await reader.ReadToEndAsync();
        var sigHeader = Request.Headers["Asher-Signature"].ToString();

        try
        {
            var evt = Webhook.ConstructEvent(payload, sigHeader, _webhookSecret);
            // handle evt.Type / evt.GetData<EventData>()
            return Ok();
        }
        catch (SignatureVerificationException)
        {
            return Unauthorized();
        }
    }
}
```

Do **not** put a `[FromBody]` parameter on the same action/handler — once the
framework's JSON formatter has consumed and deserialized the body, the raw bytes
used for signing are gone (or, if you read the raw body first as shown above,
model binding will simply see an already-consumed stream). Read the raw body
yourself and parse `evt.GetData<EventData>()` (or `PingEventData` for `"ping"`
events) after verification succeeds instead.

## License

MIT
